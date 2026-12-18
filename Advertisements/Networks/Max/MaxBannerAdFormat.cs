#if UNITY_ADVERTISEMENTS && UNITY_MAX
using System;
using UnityEngine;
namespace Unity.Advertisements.Max
{
    [CreateAssetMenu(
    fileName = "max_banner_format",
    menuName = AdUtility.AD_MAX_SUBMENU_FORMAT + "Banner")]
    public class MaxBannerAdFormat : MaxBannerAdAdaptiveFormat
    {
        [SerializeField] private bool isAdaptive = true;
        [SerializeField] private MaxSdk.AdViewPosition adPosition = MaxSdk.AdViewPosition.BottomCenter;
        [SerializeField] private Color adBackGroundColor = Color.black;

        internal Action<string, MaxSdk.AdInfo> onAdLoadedEvent;
        internal Action<string, MaxSdk.ErrorInfo> onAdLoadFailedEvent;
        internal Action<string, MaxSdk.AdInfo> onAdClickedEvent;
        internal Action<string, MaxSdk.AdInfo> onAdRevenuePaidEvent;
        internal Action<string, MaxSdk.AdInfo> onAdExpandedEvent;
        internal Action<string, MaxSdk.AdInfo> onAdCollapsedEvent;

        public override void Initialize()
        {
            base.Initialize();
            var adViewConfiguration = new MaxSdk.AdViewConfiguration(adPosition) { IsAdaptive = isAdaptive };
            MaxSdk.CreateBanner(adUnitId, adViewConfiguration);
            MaxSdk.SetBannerBackgroundColor(adUnitId, adBackGroundColor);
            // Placement right after create, so every load and refresh carries it.
            MaxSdk.SetBannerPlacement(adUnitId, ViewPlacement);

            MaxSdkCallbacks.Banner.OnAdLoadedEvent += OnAdLoadedEvent;
            MaxSdkCallbacks.Banner.OnAdLoadFailedEvent += OnAdLoadFailedEvent;
            MaxSdkCallbacks.Banner.OnAdClickedEvent += OnAdClickedEvent;
            MaxSdkCallbacks.Banner.OnAdRevenuePaidEvent += OnAdRevenuePaidEvent;
            MaxSdkCallbacks.Banner.OnAdExpandedEvent += OnAdExpandedEvent;
            MaxSdkCallbacks.Banner.OnAdCollapsedEvent += OnAdCollapsedEvent;

            Hide();
        }

        public override void CleanUp()
        {
            base.CleanUp();
            MaxSdkCallbacks.Banner.OnAdLoadedEvent -= OnAdLoadedEvent;
            MaxSdkCallbacks.Banner.OnAdLoadFailedEvent -= OnAdLoadFailedEvent;
            MaxSdkCallbacks.Banner.OnAdClickedEvent -= OnAdClickedEvent;
            MaxSdkCallbacks.Banner.OnAdRevenuePaidEvent -= OnAdRevenuePaidEvent;
            MaxSdkCallbacks.Banner.OnAdExpandedEvent -= OnAdExpandedEvent;
            MaxSdkCallbacks.Banner.OnAdCollapsedEvent -= OnAdCollapsedEvent;
        }

        public override void Load()
        {
            MaxSdk.LoadBanner(adUnitId);
        }

        public override bool IsReady()
        {
            return true;
        }

        public override void Show()
        {
            MaxSdk.ShowBanner(adUnitId);
        }

        public override void Hide()
        {
            MaxSdk.HideBanner(adUnitId);
        }

        public override void Destroy()
        {
            MaxSdk.DestroyBanner(adUnitId);
        }

        public override void StopAutoRefresh()
        {
            MaxSdk.StopBannerAutoRefresh(adUnitId);
        }

        public override void StartAutoRefresh()
        {
            MaxSdk.StartBannerAutoRefresh(adUnitId);
        }

        public override Rect GetLayout()
        {
            return MaxSdk.GetBannerLayout(adUnitId);
        }

        public override float GetHeight()
        {
            return MaxSdkUtils.GetAdaptiveBannerHeight();
        }

        public override void UpdatePosition(float x, float y)
        {
            MaxSdk.UpdateBannerPosition(adUnitId, x, y);
        }

        protected virtual void OnAdLoadedEvent(string adUnitId, MaxSdk.AdInfo adInfo)
        {
            Debug.Log($"[Max] Banner ad loaded for ad unit ID: {adUnitId}");
            onAdLoadedEvent?.Invoke(adUnitId, adInfo);
            RaiseLoadCompleted(true);
        }

        protected virtual void OnAdLoadFailedEvent(string adUnitId, MaxSdk.ErrorInfo errorInfo)
        {
            Debug.Log($"[Max] Failed to load banner ad for ad unit ID: {adUnitId}. Error: {errorInfo.Message} (Code: {errorInfo.Code})");
            onAdLoadFailedEvent?.Invoke(adUnitId, errorInfo);
            RaiseLoadCompleted(false);
        }

        protected virtual void OnAdClickedEvent(string adUnitId, MaxSdk.AdInfo adInfo)
        {
            Debug.Log($"[Max] Banner ad clicked for ad unit ID: {adUnitId}");
            onAdClickedEvent?.Invoke(adUnitId, adInfo);
        }

        protected virtual void OnAdRevenuePaidEvent(string adUnitId, MaxSdk.AdInfo adInfo)
        {
            Debug.Log($"[Max] Banner ad revenue paid for ad unit ID: {adUnitId}. Revenue: {adInfo.Revenue} USD");
            onAdRevenuePaidEvent?.Invoke(adUnitId, adInfo);
            RaiseRevenuePaid(new AdRevenueInfo(adInfo.Revenue, adInfo.NetworkName, adUnitId, adInfo.AdFormat, adInfo.Placement));
        }

        protected virtual void OnAdExpandedEvent(string adUnitId, MaxSdk.AdInfo adInfo)
        {
            Debug.Log($"[Max] Banner ad expanded for ad unit ID: {adUnitId}");
            onAdExpandedEvent?.Invoke(adUnitId, adInfo);
        }

        protected virtual void OnAdCollapsedEvent(string adUnitId, MaxSdk.AdInfo adInfo)
        {
            Debug.Log($"[Max] Banner ad collapsed for ad unit ID: {adUnitId}");
            onAdCollapsedEvent?.Invoke(adUnitId, adInfo);
        }
    }
}
#endif