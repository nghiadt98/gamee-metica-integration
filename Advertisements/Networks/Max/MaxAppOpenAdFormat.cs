#if UNITY_ADVERTISEMENTS && UNITY_MAX
using System;
using UnityEngine;
namespace Unity.Advertisements.Max
{
    [CreateAssetMenu(
    fileName = "max_app_open_ad",
    menuName = AdUtility.AD_MAX_SUBMENU_FORMAT + "App Open")]
    public class MaxAppOpenAdFormat : AppOpenFormat
    {
        internal Action<string, MaxSdk.AdInfo> onAdClickedEvent;
        internal Action<string, MaxSdk.AdInfo> onAdDisplayedEvent;
        internal Action<string, MaxSdk.ErrorInfo, MaxSdk.AdInfo> onAdDisplayFailedEvent;
        internal Action<string, MaxSdk.AdInfo> onAdHiddenEvent;
        internal Action<string, MaxSdk.AdInfo> onAdLoadedEvent;
        internal Action<string, MaxSdk.ErrorInfo> onAdLoadFailedEvent;
        internal Action<string, MaxSdk.AdInfo> onAdRevenuePaidEvent;

        public override void Initialize()
        {
            MaxSdkCallbacks.AppOpen.OnAdClickedEvent += OnAdClickedEvent;
            MaxSdkCallbacks.AppOpen.OnAdDisplayedEvent += OnAdDisplayedEvent;
            MaxSdkCallbacks.AppOpen.OnAdDisplayFailedEvent += OnAdDisplayFailedEvent;
            MaxSdkCallbacks.AppOpen.OnAdHiddenEvent += OnAdHiddenEvent;
            MaxSdkCallbacks.AppOpen.OnAdLoadedEvent += OnAdLoadedEvent;
            MaxSdkCallbacks.AppOpen.OnAdLoadFailedEvent += OnAdLoadFailedEvent;
            MaxSdkCallbacks.AppOpen.OnAdRevenuePaidEvent += OnAdRevenuePaidEvent;
        }

        public override void Load()
        {
            MaxSdk.LoadAppOpenAd(adUnitId);
        }

        public override bool IsReady()
        {
            return MaxSdk.IsAppOpenAdReady(adUnitId);
        }

        public override void Show()
        {
            MaxSdk.ShowAppOpenAd(adUnitId);
        }

        protected virtual void OnAdClickedEvent(string adUnitId, MaxSdk.AdInfo adInfo)
        {
            Debug.Log($"[Max] Ad clicked for ad unit ID: {adUnitId}");
            onAdClickedEvent?.Invoke(adUnitId, adInfo);
        }

        protected virtual void OnAdDisplayedEvent(string adUnitId, MaxSdk.AdInfo adInfo)
        {
            Debug.Log($"[Max] Ad displayed for ad unit ID: {adUnitId}");
            onAdDisplayedEvent?.Invoke(adUnitId, adInfo);
        }

        protected virtual void OnAdDisplayFailedEvent(string adUnitId, MaxSdk.ErrorInfo errorInfo, MaxSdk.AdInfo adInfo)
        {
            Debug.LogWarning($"[Max] Failed to display ad for ad unit ID: {adUnitId}. Error: {errorInfo.Message} (Code: {errorInfo.Code})");
            Load();
            onAdDisplayFailedEvent?.Invoke(adUnitId, errorInfo, adInfo);
            AdDisplayFailed();
        }

        protected virtual void OnAdHiddenEvent(string adUnitId, MaxSdk.AdInfo adInfo)
        {
            Debug.Log($"[Max] Ad hidden for ad unit ID: {adUnitId}");
            Load();
            onAdHiddenEvent?.Invoke(adUnitId, adInfo);
            AdHidden();
        }

        protected virtual void OnAdLoadedEvent(string adUnitId, MaxSdk.AdInfo adInfo)
        {
            Debug.Log($"[Max] Ad loaded for ad unit ID: {adUnitId}");
            onAdLoadedEvent?.Invoke(adUnitId, adInfo);
        }

        protected virtual void OnAdLoadFailedEvent(string adUnitId, MaxSdk.ErrorInfo errorInfo)
        {
            Debug.LogWarning($"[Max] Failed to load ad for ad unit ID: {adUnitId}. Error: {errorInfo.Message} (Code: {errorInfo.Code})");
            onAdLoadFailedEvent?.Invoke(adUnitId, errorInfo);
        }

        protected virtual void OnAdRevenuePaidEvent(string adUnitId, MaxSdk.AdInfo adInfo)
        {
            Debug.Log($"[Max] Ad revenue paid for ad unit ID: {adUnitId}. Revenue: {adInfo.Revenue} USD");
            onAdRevenuePaidEvent?.Invoke(adUnitId, adInfo);
        }
    }
}
#endif
