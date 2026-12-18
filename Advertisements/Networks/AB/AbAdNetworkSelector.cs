#if UNITY_ADVERTISEMENTS
using System;
using AB.Assignment;
using Cysharp.Threading.Tasks;
using SOA;
using UnityEngine;

namespace Unity.Advertisements.AB
{
    /// <summary>
    /// Starts exactly one ad network per session: MeticaNetwork for the Metica group, the
    /// baseline network (MaxNetwork) for Baseline, unassigned and kill switch.
    /// Waits for the Firebase Remote Config result (at most remoteConfigTimeout seconds) so a
    /// fresh install can be assigned in its first session.
    /// </summary>
    public class AbAdNetworkSelector : SOArchitectureMono
    {
        [SerializeField] private AdNetwork baselineNetwork;
        [SerializeField] private AdNetwork meticaNetwork;
        [Tooltip("Max seconds to wait for Firebase Remote Config before starting ads.")]
        [SerializeField] private float remoteConfigTimeout = 5f;

        private AdNetwork _activeNetwork;
        private bool _isStarted;

        protected override void Awake()
        {
            base.Awake();
            // The selector starts the networks itself; they must not start on their own Start.
            if (baselineNetwork) baselineNetwork.DisableAutoInitialize();
            if (meticaNetwork) meticaNetwork.DisableAutoInitialize();
        }

        public override void Initialize()
        {
            base.Initialize();
            if (_isStarted) return;
            _isStarted = true;
            StartAdsAsync().Forget();
        }

        private async UniTaskVoid StartAdsAsync()
        {
            var token = this.GetCancellationTokenOnDestroy();
            try
            {
                if (!AbAdRoute.IsRemoteConfigReported)
                {
                    await UniTask.WhenAny(
                        UniTask.WaitUntil(() => AbAdRoute.IsRemoteConfigReported, cancellationToken: token),
                        UniTask.Delay(TimeSpan.FromSeconds(remoteConfigTimeout), DelayType.Realtime, cancellationToken: token));
                }
            }
            catch (OperationCanceledException)
            {
                return;
            }

            if (!AbAdRoute.IsRemoteConfigReported)
                Debug.LogWarning($"[ABAssignment] Remote Config not received within {remoteConfigTimeout}s, starting ads anyway.");

            // First read of Current decides (and locks) this session's group. Main thread.
            var assignment = ABAssignment.Current;
            bool runMetica = assignment.RunMetica && meticaNetwork != null;
            AbAdRoute.Decide(runMetica);
            _activeNetwork = runMetica ? meticaNetwork : baselineNetwork;
            Debug.Log($"[ABAssignment] Group {assignment.Group}, starting {(runMetica ? "MeticaSDK" : "own MAX")} ads.");

            if (_activeNetwork == null)
            {
                Debug.LogError("[ABAssignment] No ad network assigned on AbAdNetworkSelector.");
                return;
            }

            // Both SDKs get the package's user id on both routes.
            _activeNetwork.UserId = ABAssignment.UserId;
            _activeNetwork.InitializeCompleted += OnNetworkInitialized;
            ABAssignment.ReportAdsInit(AdsInitStage.Started);
            _activeNetwork.Initialize();
        }

        private void OnNetworkInitialized(AdNetworkInitResult result)
        {
            _activeNetwork.InitializeCompleted -= OnNetworkInitialized;
            if (result.Success)
                ABAssignment.ReportAdsInit(AdsInitStage.Succeeded, null, result.MeticaUserGroup, result.ForcedHoldout);
            else
                ABAssignment.ReportAdsInit(AdsInitStage.Failed, result.Error);
            AbAdRoute.MarkNetworkReady();
        }
    }
}
#endif
