#if UNITY_ADVERTISEMENTS && UNITY_MAX
using Metica;
using Metica.Ads;
using UnityEngine;

namespace Unity.Advertisements.Metica
{
    [CreateAssetMenu(
    fileName = "metica_banner_format",
    menuName = AdUtility.AD_METICA_SUBMENU_FORMAT + "Banner")]
    public class MeticaBannerAdFormat : BannerAdFormat
    {
        [SerializeField] private bool isAdaptive = false;
        [SerializeField] private MeticaAdViewPosition adPosition = MeticaAdViewPosition.BottomCenter;
        [SerializeField] private Color adBackGroundColor = Color.black;

        private bool _isCreated;
        // Requested before the banner exists (the SDK drops calls on an ad unit that is not created yet).
        private bool _wantShow;
        private bool _wantAutoRefreshStopped;

        public override void Initialize()
        {
            base.Initialize();
            CreateBannerView();

            MeticaAdsCallbacks.Banner.OnAdLoadSuccess += OnAdLoaded;
            MeticaAdsCallbacks.Banner.OnAdLoadFailed += OnAdLoadFailed;
            MeticaAdsCallbacks.Banner.OnAdClicked += OnAdClicked;
            MeticaAdsCallbacks.Banner.OnAdRevenuePaid += OnAdRevenuePaid;

            if (_wantAutoRefreshStopped) MeticaSdk.Ads.StopBannerAutoRefresh(adUnitId);
            if (_wantShow) MeticaSdk.Ads.ShowBanner(adUnitId);
            else MeticaSdk.Ads.HideBanner(adUnitId);
        }

        public override void CleanUp()
        {
            base.CleanUp();
            MeticaAdsCallbacks.Banner.OnAdLoadSuccess -= OnAdLoaded;
            MeticaAdsCallbacks.Banner.OnAdLoadFailed -= OnAdLoadFailed;
            MeticaAdsCallbacks.Banner.OnAdClicked -= OnAdClicked;
            MeticaAdsCallbacks.Banner.OnAdRevenuePaid -= OnAdRevenuePaid;
        }

        // Every (re-)create goes through here, so the placement is set again after each one.
        private void CreateBannerView()
        {
            MeticaSdk.Ads.CreateBanner(adUnitId, new MeticaAdViewConfiguration(adPosition));
            // Setters only after CreateBanner.
            MeticaSdk.Ads.SetBannerExtraParameter(adUnitId, "adaptive_banner", isAdaptive ? "true" : "false");
            MeticaSdk.Ads.SetBannerBackgroundColor(adUnitId, "#" + ColorUtility.ToHtmlStringRGB(adBackGroundColor));
            MeticaSdk.Ads.SetBannerPlacement(adUnitId, ViewPlacement);
            _isCreated = true;
        }

        public override void Load()
        {
            if (_isCreated) MeticaSdk.Ads.LoadBanner(adUnitId);
        }

        public override bool IsReady() => true;

        public override void Show()
        {
            _wantShow = true;
            if (_isCreated) MeticaSdk.Ads.ShowBanner(adUnitId);
        }

        public override void Hide()
        {
            _wantShow = false;
            if (_isCreated) MeticaSdk.Ads.HideBanner(adUnitId);
        }

        public override void Destroy()
        {
            _wantShow = false;
            if (!_isCreated) return;
            _isCreated = false;
            MeticaSdk.Ads.DestroyBanner(adUnitId);
        }

        public override void StopAutoRefresh()
        {
            _wantAutoRefreshStopped = true;
            if (_isCreated) MeticaSdk.Ads.StopBannerAutoRefresh(adUnitId);
        }

        public override void StartAutoRefresh()
        {
            _wantAutoRefreshStopped = false;
            if (_isCreated) MeticaSdk.Ads.StartBannerAutoRefresh(adUnitId);
        }

        public override Rect GetLayout()
        {
            if (!_isCreated) return Rect.zero;
            var layout = MeticaSdk.Ads.GetBannerLayout(adUnitId);
            return new Rect((float)layout.OriginX, (float)layout.OriginY, (float)layout.Width, (float)layout.Height);
        }

        // Same source as MaxBannerAdFormat, so the layout under the banner is identical in both AB groups.
        public override float GetHeight() => MaxSdkUtils.GetAdaptiveBannerHeight();

        public override void UpdatePosition(float x, float y)
        {
            if (_isCreated) MeticaSdk.Ads.UpdateBannerPositionCoordinates(adUnitId, x, y);
        }

        protected virtual void OnAdLoaded(MeticaAd ad)
        {
            Debug.Log($"[Metica] Banner ad loaded for ad unit ID: {adUnitId}");
            RaiseLoadCompleted(true);
        }

        // The SDK refreshes banners itself; no app-side retry (same as the MAX route).
        protected virtual void OnAdLoadFailed(MeticaAdError error)
        {
            Debug.Log($"[Metica] Failed to load banner ad for ad unit ID: {adUnitId}. Error: {error.message} (Code: {error.code})");
            RaiseLoadCompleted(false);
        }

        protected virtual void OnAdClicked(MeticaAd ad)
        {
            Debug.Log($"[Metica] Banner ad clicked for ad unit ID: {adUnitId}");
        }

        protected virtual void OnAdRevenuePaid(MeticaAd ad)
        {
            Debug.Log($"[Metica] Banner ad revenue paid for ad unit ID: {adUnitId}. Revenue: {ad.revenue} USD");
            RaiseRevenuePaid(new AdRevenueInfo(ad.revenue ?? 0d, ad.networkName, adUnitId, ad.adFormat, ad.placementTag));
        }
    }
}
#endif
