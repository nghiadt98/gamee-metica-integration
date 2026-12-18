#if UNITY_ADVERTISEMENTS && UNITY_MAX
using Metica;
using Metica.Ads;
using UnityEngine;

namespace Unity.Advertisements.Metica
{
    [CreateAssetMenu(
    fileName = "metica_inter_format",
    menuName = AdUtility.AD_METICA_SUBMENU_FORMAT + "Inter")]
    public class MeticaInterAdFormat : InterAdFormat
    {
        public override void Initialize()
        {
            base.Initialize();
            MeticaAdsCallbacks.Interstitial.OnAdLoadSuccess += OnAdLoaded;
            MeticaAdsCallbacks.Interstitial.OnAdLoadFailed += OnAdLoadFailed;
            MeticaAdsCallbacks.Interstitial.OnAdShowSuccess += OnAdDisplayed;
            MeticaAdsCallbacks.Interstitial.OnAdShowFailed += OnAdDisplayFailed;
            MeticaAdsCallbacks.Interstitial.OnAdHidden += OnAdHidden;
            MeticaAdsCallbacks.Interstitial.OnAdClicked += OnAdClicked;
            MeticaAdsCallbacks.Interstitial.OnAdRevenuePaid += OnAdRevenuePaid;

            Load();
        }

        public override void CleanUp()
        {
            CancelLoadRetry();
            base.CleanUp();
            MeticaAdsCallbacks.Interstitial.OnAdLoadSuccess -= OnAdLoaded;
            MeticaAdsCallbacks.Interstitial.OnAdLoadFailed -= OnAdLoadFailed;
            MeticaAdsCallbacks.Interstitial.OnAdShowSuccess -= OnAdDisplayed;
            MeticaAdsCallbacks.Interstitial.OnAdShowFailed -= OnAdDisplayFailed;
            MeticaAdsCallbacks.Interstitial.OnAdHidden -= OnAdHidden;
            MeticaAdsCallbacks.Interstitial.OnAdClicked -= OnAdClicked;
            MeticaAdsCallbacks.Interstitial.OnAdRevenuePaid -= OnAdRevenuePaid;
        }

        public override void Load() => MeticaSdk.Ads.LoadInterstitial(adUnitId);
        public override bool IsReady() => MeticaSdk.Ads.IsInterstitialReady(adUnitId);
        public override void Show() => MeticaSdk.Ads.ShowInterstitial(adUnitId, placement);

        protected virtual void OnAdLoaded(MeticaAd ad)
        {
            Debug.Log($"[Metica] Interstitial ad loaded for ad unit ID: {adUnitId}");
            ResetLoadRetry();
            RaiseLoadCompleted(true);
        }

        protected virtual void OnAdLoadFailed(MeticaAdError error)
        {
            Debug.Log($"[Metica] Failed to load interstitial ad for ad unit ID: {adUnitId}. Error: {error.message} (Code: {error.code})");
            RaiseLoadCompleted(false);
            ScheduleLoadRetry();
        }

        protected virtual void OnAdDisplayed(MeticaAd ad)
        {
            Debug.Log($"[Metica] Interstitial ad displayed for ad unit ID: {adUnitId}");
            RaiseDisplayed();
        }

        // A failed show does not fire OnAdHidden: reload here so the format keeps an ad ready.
        protected virtual void OnAdDisplayFailed(MeticaAd ad, MeticaAdError error)
        {
            Debug.Log($"[Metica] Failed to display interstitial ad for ad unit ID: {adUnitId}. Error: {error.message} (Code: {error.code})");
            Load();
            AdDisplayFailed();
        }

        protected virtual void OnAdHidden(MeticaAd ad)
        {
            Debug.Log($"[Metica] Interstitial ad hidden for ad unit ID: {adUnitId}");
            AdHidden();
            Load();
        }

        protected virtual void OnAdClicked(MeticaAd ad)
        {
            Debug.Log($"[Metica] Interstitial ad clicked for ad unit ID: {adUnitId}");
        }

        protected virtual void OnAdRevenuePaid(MeticaAd ad)
        {
            Debug.Log($"[Metica] Interstitial ad revenue paid for ad unit ID: {adUnitId}. Revenue: {ad.revenue} USD");
            RaiseRevenuePaid(new AdRevenueInfo(ad.revenue ?? 0d, ad.networkName, adUnitId, ad.adFormat, ad.placementTag));
        }
    }
}
#endif
