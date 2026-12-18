#if UNITY_ADVERTISEMENTS && UNITY_MAX
using System;
using UnityEngine;
namespace Unity.Advertisements.Max
{
    [CreateAssetMenu(
    fileName = "max_inter_format",
    menuName = AdUtility.AD_MAX_SUBMENU_FORMAT + "Inter")]
    public class MaxInterAdFormat : InterAdFormat
    {
        internal Action<string, MaxSdk.AdInfo> onAdLoadedEvent;
        internal Action<string, MaxSdk.ErrorInfo> onAdLoadFailedEvent;
        internal Action<string, MaxSdk.AdInfo> onAdDisplayedEvent;
        internal Action<string, MaxSdk.AdInfo> onAdClickedEvent;
        internal Action<string, MaxSdk.AdInfo> onAdHiddenEvent;
        internal Action<string, MaxSdk.AdInfo> onAdRevenuePaidEvent;
        internal Action<string, MaxSdk.ErrorInfo, MaxSdk.AdInfo> onAdFailedToDisplayEvent;

        public override void Initialize()
        {
            base.Initialize();
            MaxSdkCallbacks.Interstitial.OnAdLoadedEvent += OnAdLoadedEvent;
            MaxSdkCallbacks.Interstitial.OnAdLoadFailedEvent += OnAdLoadFailedEvent;
            MaxSdkCallbacks.Interstitial.OnAdDisplayedEvent += OnAdDisplayedEvent;
            MaxSdkCallbacks.Interstitial.OnAdClickedEvent += OnAdClickedEvent;
            MaxSdkCallbacks.Interstitial.OnAdRevenuePaidEvent += OnAdRevenuePaidEvent;
            MaxSdkCallbacks.Interstitial.OnAdHiddenEvent += OnAdHiddenEvent;
            MaxSdkCallbacks.Interstitial.OnAdDisplayFailedEvent += OnAdFailedToDisplayEvent;

            Load();
        }

        public override void CleanUp()
        {
            CancelLoadRetry();
            base.CleanUp();

            MaxSdkCallbacks.Interstitial.OnAdLoadedEvent -= OnAdLoadedEvent;
            MaxSdkCallbacks.Interstitial.OnAdLoadFailedEvent -= OnAdLoadFailedEvent;
            MaxSdkCallbacks.Interstitial.OnAdDisplayedEvent -= OnAdDisplayedEvent;
            MaxSdkCallbacks.Interstitial.OnAdClickedEvent -= OnAdClickedEvent;
            MaxSdkCallbacks.Interstitial.OnAdRevenuePaidEvent -= OnAdRevenuePaidEvent;
            MaxSdkCallbacks.Interstitial.OnAdHiddenEvent -= OnAdHiddenEvent;
            MaxSdkCallbacks.Interstitial.OnAdDisplayFailedEvent -= OnAdFailedToDisplayEvent;
        }

        public override void Load()
        {
            MaxSdk.LoadInterstitial(adUnitId);
        }

        public override bool IsReady()
        {
            return MaxSdk.IsInterstitialReady(adUnitId);
        }

        public override void Show()
        {
            MaxSdk.ShowInterstitial(adUnitId, placement);
        }

        protected virtual void OnAdLoadedEvent(string adUnitId, MaxSdk.AdInfo adInfo)
        {
            Debug.Log($"[Max] Interstitial ad loaded successfully for ad unit ID: {adUnitId}");
            onAdLoadedEvent?.Invoke(adUnitId, adInfo);
            ResetLoadRetry();
            RaiseLoadCompleted(true);
        }

        protected virtual void OnAdLoadFailedEvent(string adUnitId, MaxSdk.ErrorInfo errorInfo)
        {
            Debug.Log($"[Max] Failed to load interstitial ad for ad unit ID: {adUnitId}. Error: {errorInfo.Message} (Code: {errorInfo.Code})");
            onAdLoadFailedEvent?.Invoke(adUnitId, errorInfo);
            RaiseLoadCompleted(false);
            ScheduleLoadRetry();
        }

        protected virtual void OnAdDisplayedEvent(string adUnitId, MaxSdk.AdInfo adInfo)
        {
            Debug.Log($"[Max] Interstitial ad displayed for ad unit ID: {adUnitId}");
            onAdDisplayedEvent?.Invoke(adUnitId, adInfo);
            RaiseDisplayed();
        }

        protected virtual void OnAdFailedToDisplayEvent(string adUnitId, MaxSdk.ErrorInfo errorInfo, MaxSdk.AdInfo adInfo)
        {
            Debug.Log($"[Max] Failed to display interstitial ad for ad unit ID: {adUnitId}. Error: {errorInfo.Message} (Code: {errorInfo.Code})");
            Load();
            onAdFailedToDisplayEvent?.Invoke(adUnitId, errorInfo, adInfo);
            AdDisplayFailed();
        }

        protected virtual void OnAdClickedEvent(string adUnitId, MaxSdk.AdInfo adInfo)
        {
            Debug.Log($"[Max] Interstitial ad clicked for ad unit ID: {adUnitId}");
            onAdClickedEvent?.Invoke(adUnitId, adInfo);
        }

        protected virtual void OnAdHiddenEvent(string adUnitId, MaxSdk.AdInfo adInfo)
        {
            Debug.Log($"[Max] Interstitial ad hidden for ad unit ID: {adUnitId}");
            onAdHiddenEvent?.Invoke(adUnitId, adInfo);
            AdHidden();
            Load();
        }

        protected virtual void OnAdRevenuePaidEvent(string adUnitId, MaxSdk.AdInfo adInfo)
        {
            Debug.Log($"[Max] Interstitial ad revenue paid for ad unit ID: {adUnitId}. Revenue: {adInfo.Revenue} USD");
            onAdRevenuePaidEvent?.Invoke(adUnitId, adInfo);
            RaiseRevenuePaid(new AdRevenueInfo(adInfo.Revenue, adInfo.NetworkName, adUnitId, adInfo.AdFormat, adInfo.Placement));
        }
    }
}
#endif