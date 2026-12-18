#if UNITY_ADVERTISEMENTS && UNITY_MAX
using Metica;
using Metica.Ads;
using UnityEngine;

namespace Unity.Advertisements.Metica
{
    /// <summary>
    /// MeticaSDK network. MeticaSDK initializes AppLovin MAX itself (mediation = MAX), so this
    /// network replaces MaxNetwork for players on the Metica route; never initialize both.
    /// </summary>
    public class MeticaNetwork : AdNetwork
    {
        [Header("AppLovin MAX (mediated by MeticaSDK)")]
        [SerializeField] private string maxSdkKey = "";

        [Header("MAX consent flow (same settings as the MAX route)")]
        [SerializeField] private bool consentFlowEnabled = true;
        [SerializeField] private bool showTermsAndPrivacyPolicyAlertInGdpr = true;
        [SerializeField] private string privacyPolicyUrl = "https://gameestudio.com/privacy/";

        [Header("Debug")]
        [SerializeField] private bool isShowMediationDebugger = false;
        [SerializeField] private bool isTestDevice = false;

        private static bool _isStarted;

        public override void Initialize()
        {
            base.Initialize();
            if (_isStarted) return;
            _isStarted = true;

            MeticaSdk.SetLogEnabled(Debug.isDebugBuild);
            // Native thread, like MAX's own fullscreen revenue callbacks: revenue is reported even if the
            // app is killed while the ad is showing. Foundation ad handlers report Adjust right away and
            // move the Unity-side tracking to the main thread, identically for both AB groups.
            MeticaAds.RevenueCallbackDelivery = CallbackDelivery.NativeThread;

            var cmpFlow = new MeticaCmpFlowSettings(
                enabled: consentFlowEnabled,
                showTermsAndPrivacyPolicyAlertInGdpr: showTermsAndPrivacyPolicyAlertInGdpr,
                privacyPolicyUri: privacyPolicyUrl);
            var config = new MeticaInitConfig(MeticaConfig.ApiKey, MeticaConfig.AppId,
                string.IsNullOrEmpty(UserId) ? null : UserId, cmpFlow);
            var mediation = new MeticaMediationInfo(MeticaMediationInfo.MeticaMediationType.MAX, maxSdkKey);

            Debug.Log("[Metica] Initializing MeticaSDK");
            MeticaSdk.Initialize(config, mediation, OnMeticaInitialized, OnCmpFlowCompleted);
        }

        protected virtual void OnMeticaInitialized(MeticaInitResponse response)
        {
            var smartFloors = response?.SmartFloors;
            Debug.Log($"[Metica] Initialized. Group: {smartFloors?.UserGroup}, forced holdout: {smartFloors?.IsForcedHoldout}");

            OnInitialized();
            // MeticaSDK does not fail init: on error it returns a forced holdout, reported as success.
            RaiseInitializeCompleted(new AdNetworkInitResult(true, null,
                smartFloors?.UserGroup.ToString(), smartFloors?.IsForcedHoldout));

            if (isShowMediationDebugger) MeticaSdk.Ads.Max.ShowMediationDebugger();
            if (isTestDevice) MeticaSdk.Ads.Max.SetExtraParameter("google_test_device_hashed_id", SystemInfo.deviceUniqueIdentifier);
        }

        protected virtual void OnCmpFlowCompleted(string error)
        {
            if (error == null) Debug.Log("[Metica] MAX consent flow completed");
            else Debug.LogWarning($"[Metica] MAX consent flow finished with error: {error}");
        }
    }
}
#endif
