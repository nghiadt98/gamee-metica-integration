#if UNITY_ADVERTISEMENTS && UNITY_MAX
using Metica;
using Metica.Ads;
using UnityEngine;

namespace Unity.Advertisements.Metica
{
    [CreateAssetMenu(
    fileName = "metica_reward_format",
    menuName = AdUtility.AD_METICA_SUBMENU_FORMAT + "Reward")]
    public class MeticaRewardAdFormat : RewardAdFormat
    {
        public override void Initialize()
        {
            base.Initialize();
            MeticaAdsCallbacks.Rewarded.OnAdLoadSuccess += OnAdLoaded;
            MeticaAdsCallbacks.Rewarded.OnAdLoadFailed += OnAdLoadFailed;
            MeticaAdsCallbacks.Rewarded.OnAdShowSuccess += OnAdDisplayed;
            MeticaAdsCallbacks.Rewarded.OnAdShowFailed += OnAdDisplayFailed;
            MeticaAdsCallbacks.Rewarded.OnAdHidden += OnAdHidden;
            MeticaAdsCallbacks.Rewarded.OnAdClicked += OnAdClicked;
            MeticaAdsCallbacks.Rewarded.OnAdRewarded += OnAdRewarded;
            MeticaAdsCallbacks.Rewarded.OnAdRevenuePaid += OnAdRevenuePaid;

            Load();
        }

        public override void CleanUp()
        {
            CancelLoadRetry();
            base.CleanUp();
            MeticaAdsCallbacks.Rewarded.OnAdLoadSuccess -= OnAdLoaded;
            MeticaAdsCallbacks.Rewarded.OnAdLoadFailed -= OnAdLoadFailed;
            MeticaAdsCallbacks.Rewarded.OnAdShowSuccess -= OnAdDisplayed;
            MeticaAdsCallbacks.Rewarded.OnAdShowFailed -= OnAdDisplayFailed;
            MeticaAdsCallbacks.Rewarded.OnAdHidden -= OnAdHidden;
            MeticaAdsCallbacks.Rewarded.OnAdClicked -= OnAdClicked;
            MeticaAdsCallbacks.Rewarded.OnAdRewarded -= OnAdRewarded;
            MeticaAdsCallbacks.Rewarded.OnAdRevenuePaid -= OnAdRevenuePaid;
        }

        public override void Load() => MeticaSdk.Ads.LoadRewarded(adUnitId);
        public override bool IsReady() => MeticaSdk.Ads.IsRewardedReady(adUnitId);
        public override void Show() => MeticaSdk.Ads.ShowRewarded(adUnitId, placement);

        protected virtual void OnAdLoaded(MeticaAd ad)
        {
            Debug.Log($"[Metica] Rewarded ad loaded for ad unit ID: {adUnitId}");
            ResetLoadRetry();
            RaiseLoadCompleted(true);
        }

        protected virtual void OnAdLoadFailed(MeticaAdError error)
        {
            Debug.Log($"[Metica] Failed to load rewarded ad for ad unit ID: {adUnitId}. Error: {error.message} (Code: {error.code})");
            RaiseLoadCompleted(false);
            ScheduleLoadRetry();
            AdLoadFailed();
        }

        protected virtual void OnAdDisplayed(MeticaAd ad)
        {
            Debug.Log($"[Metica] Rewarded ad displayed for ad unit ID: {adUnitId}");
            RaiseDisplayed();
            AdDisplayed();
        }

        // Same as MaxRewardAdFormat: reload, no game callback. A failed show does not fire OnAdHidden.
        protected virtual void OnAdDisplayFailed(MeticaAd ad, MeticaAdError error)
        {
            Debug.Log($"[Metica] Failed to display rewarded ad for ad unit ID: {adUnitId}. Error: {error.message} (Code: {error.code})");
            if (isLoadAdWhenFailed) Load();
        }

        protected virtual void OnAdHidden(MeticaAd ad)
        {
            Debug.Log($"[Metica] Rewarded ad hidden for ad unit ID: {adUnitId}");
            if (isLoadAdWhenHidden) Load();
            AdHidden();
        }

        protected virtual void OnAdClicked(MeticaAd ad)
        {
            Debug.Log($"[Metica] Rewarded ad clicked for ad unit ID: {adUnitId}");
        }

        protected virtual void OnAdRewarded(MeticaAd ad)
        {
            Debug.Log($"[Metica] Rewarded ad granted reward for ad unit ID: {adUnitId}");
            AdReceivedReward();
        }

        protected virtual void OnAdRevenuePaid(MeticaAd ad)
        {
            Debug.Log($"[Metica] Rewarded ad revenue paid for ad unit ID: {adUnitId}. Revenue: {ad.revenue} USD");
            RaiseRevenuePaid(new AdRevenueInfo(ad.revenue ?? 0d, ad.networkName, adUnitId, ad.adFormat, ad.placementTag));
        }
    }
}
#endif
