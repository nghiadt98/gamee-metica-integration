#if UNITY_ADVERTISEMENTS && UNITY_MAX
using System;
using UnityEngine;
namespace Unity.Advertisements.Max
{
    [CreateAssetMenu(
    fileName = "max_reward_ad",
    menuName = AdUtility.AD_MAX_SUBMENU_FORMAT + "Reward")]
    public class MaxRewardAdFormat : RewardAdFormat
    {
        internal Action<string, MaxSdk.AdInfo> onAdLoadedEvent;
        internal Action<string, MaxSdk.ErrorInfo> onAdLoadFailedEvent;
        internal Action<string, MaxSdk.AdInfo> onAdDisplayedEvent;
        internal Action<string, MaxSdk.AdInfo> onAdClickedEvent;
        internal Action<string, MaxSdk.AdInfo> onAdHiddenEvent;
        internal Action<string, MaxSdk.Reward, MaxSdk.AdInfo> onAdReceivedRewardEvent;
        internal Action<string, MaxSdk.AdInfo> onAdRevenuePaidEvent;
        internal Action<string, MaxSdk.ErrorInfo, MaxSdk.AdInfo> onAdFailedToDisplayEvent;

        public override void Initialize()
        {
            base.Initialize();
            MaxSdkCallbacks.Rewarded.OnAdLoadedEvent += OnAdLoadedEvent;
            MaxSdkCallbacks.Rewarded.OnAdLoadFailedEvent += OnAdLoadFailedEvent;
            MaxSdkCallbacks.Rewarded.OnAdDisplayedEvent += OnAdDisplayedEvent;
            MaxSdkCallbacks.Rewarded.OnAdClickedEvent += OnAdClickedEvent;
            MaxSdkCallbacks.Rewarded.OnAdRevenuePaidEvent += OnAdRevenuePaidEvent;
            MaxSdkCallbacks.Rewarded.OnAdHiddenEvent += OnAdHiddenEvent;
            MaxSdkCallbacks.Rewarded.OnAdDisplayFailedEvent += OnAdFailedToDisplayEvent;
            MaxSdkCallbacks.Rewarded.OnAdReceivedRewardEvent += OnAdReceivedRewardEvent;

            Load();
        }

        public override void CleanUp()
        {
            CancelLoadRetry();
            base.CleanUp();
            MaxSdkCallbacks.Rewarded.OnAdLoadedEvent -= OnAdLoadedEvent;
            MaxSdkCallbacks.Rewarded.OnAdLoadFailedEvent -= OnAdLoadFailedEvent;
            MaxSdkCallbacks.Rewarded.OnAdDisplayedEvent -= OnAdDisplayedEvent;
            MaxSdkCallbacks.Rewarded.OnAdClickedEvent -= OnAdClickedEvent;
            MaxSdkCallbacks.Rewarded.OnAdRevenuePaidEvent -= OnAdRevenuePaidEvent;
            MaxSdkCallbacks.Rewarded.OnAdHiddenEvent -= OnAdHiddenEvent;
            MaxSdkCallbacks.Rewarded.OnAdDisplayFailedEvent -= OnAdFailedToDisplayEvent;
            MaxSdkCallbacks.Rewarded.OnAdReceivedRewardEvent -= OnAdReceivedRewardEvent;
        }

        public override void Load() => MaxSdk.LoadRewardedAd(adUnitId);
        public override bool IsReady() => MaxSdk.IsRewardedAdReady(adUnitId);

        public override void Show() => MaxSdk.ShowRewardedAd(adUnitId, placement);

        protected virtual void OnAdLoadedEvent(string adUnitId, MaxSdk.AdInfo adInfo)
        {
            Debug.Log($"[Max] Ad loaded successfully for ad unit ID: {adUnitId}");
            onAdLoadedEvent?.Invoke(adUnitId, adInfo);
            ResetLoadRetry();
            RaiseLoadCompleted(true);
        }

        protected virtual void OnAdLoadFailedEvent(string adUnitId, MaxSdk.ErrorInfo errorInfo)
        {
            Debug.Log($"[Max] Failed to load ad for ad unit ID: {adUnitId}. Error: {errorInfo.Message} (Code: {errorInfo.Code})");
            onAdLoadFailedEvent?.Invoke(adUnitId, errorInfo);
            RaiseLoadCompleted(false);
            ScheduleLoadRetry();
            AdLoadFailed();
        }

        protected virtual void OnAdDisplayedEvent(string adUnitId, MaxSdk.AdInfo adInfo)
        {
            Debug.Log($"[Max] Ad displayed successfully for ad unit ID: {adUnitId}");
            onAdDisplayedEvent?.Invoke(adUnitId, adInfo);
            RaiseDisplayed();
            AdDisplayed();
        }

        protected virtual void OnAdFailedToDisplayEvent(string adUnitId, MaxSdk.ErrorInfo errorInfo, MaxSdk.AdInfo adInfo)
        {
            Debug.Log($"[Max] Failed to display ad for ad unit ID: {adUnitId}. Error: {errorInfo.Message} (Code: {errorInfo.Code})");
            if(isLoadAdWhenFailed) Load();
            onAdFailedToDisplayEvent?.Invoke(adUnitId, errorInfo, adInfo);
        }

        protected virtual void OnAdClickedEvent(string adUnitId, MaxSdk.AdInfo adInfo)
        {
            Debug.Log($"[Max] Ad clicked for ad unit ID: {adUnitId}");
            onAdClickedEvent?.Invoke(adUnitId, adInfo);
        }

        protected virtual void OnAdHiddenEvent(string adUnitId, MaxSdk.AdInfo adInfo)
        {
            Debug.Log($"[Max] Ad hidden for ad unit ID: {adUnitId}");
            if(isLoadAdWhenHidden) Load();
            onAdHiddenEvent?.Invoke(adUnitId, adInfo);
            AdHidden();
        }

        protected virtual void OnAdReceivedRewardEvent(string adUnitId, MaxSdk.Reward reward, MaxSdk.AdInfo adInfo)
        {
            Debug.Log($"[Max] Ad received reward: {reward.Label} ({reward.Amount}) for ad unit ID: {adUnitId}");
            onAdReceivedRewardEvent?.Invoke(adUnitId, reward, adInfo);
            AdReceivedReward();
        }

        protected virtual void OnAdRevenuePaidEvent(string adUnitId, MaxSdk.AdInfo adInfo)
        {
            Debug.Log($"[Max] Ad revenue paid for ad unit ID: {adUnitId}. Revenue: {adInfo.Revenue} USD");
            onAdRevenuePaidEvent?.Invoke(adUnitId, adInfo);
            RaiseRevenuePaid(new AdRevenueInfo(adInfo.Revenue, adInfo.NetworkName, adUnitId, adInfo.AdFormat, adInfo.Placement));
        }
    }
}
#endif