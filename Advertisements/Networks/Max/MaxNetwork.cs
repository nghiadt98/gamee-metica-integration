#if UNITY_ADVERTISEMENTS && UNITY_MAX
using static MaxSdkBase;
using UnityEngine;

namespace Unity.Advertisements.Max
{
    public class MaxNetwork : AdNetwork
    {
        [SerializeField] private bool isShowMediationDebugger = false;
        [SerializeField] private bool isShowCreativeDebugger = false;
        [SerializeField] private bool isTestDevice = false;
        public override void Initialize()
        {
            base.Initialize();
            MaxSdkCallbacks.OnSdkInitializedEvent += OnSdkInitialized;
            // Same user id as the other ad route (AB test): must be set before InitializeSdk.
            if (!string.IsNullOrEmpty(UserId)) MaxSdk.SetUserId(UserId);
            MaxSdk.InitializeSdk();
        }

        protected virtual void OnSdkInitialized(SdkConfiguration config)
        {
            OnInitialized();
            RaiseInitializeCompleted(config.IsSuccessfullyInitialized
                ? new AdNetworkInitResult(true)
                : new AdNetworkInitResult(false, "MAX failed to initialize"));
            if(isShowMediationDebugger) MaxSdk.ShowMediationDebugger();
            MaxSdk.SetCreativeDebuggerEnabled(isShowCreativeDebugger);
            if (isTestDevice) MaxSdk.SetExtraParameter("google_test_device_hashed_id", SystemInfo.deviceUniqueIdentifier);
        }
    }
}
#endif