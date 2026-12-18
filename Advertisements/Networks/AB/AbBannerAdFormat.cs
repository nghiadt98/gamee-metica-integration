#if UNITY_ADVERTISEMENTS
using System;
using UnityEngine;

namespace Unity.Advertisements.AB
{
    /// <summary>
    /// Banner format that forwards to the baseline (MAX) or Metica format, depending on this
    /// session's AB route. Calls made before the chosen network is ready are remembered and
    /// replayed once it is. Point the game's BannerAd asset at this one.
    /// </summary>
    [CreateAssetMenu(
    fileName = "ab_banner_format",
    menuName = AdUtility.AD_AB_SUBMENU_FORMAT + "Banner")]
    public class AbBannerAdFormat : BannerAdFormat
    {
        [SerializeField] private BannerAdFormat baseline;
        [SerializeField] private BannerAdFormat metica;

        private bool _wantShow;
        private bool _wantAutoRefreshStopped;
        private bool _waitingForNetwork;

        private BannerAdFormat Active => AbAdRoute.RunMetica && metica != null ? metica : baseline;

        public override void Load()
        {
            if (AbAdRoute.IsNetworkReady) Active.Load();
        }

        public override bool IsReady() => true;

        public override void Show()
        {
            _wantShow = true;
            if (AbAdRoute.IsNetworkReady) ShowActive();
            else WaitForNetwork();
        }

        public override void Hide()
        {
            _wantShow = false;
            if (AbAdRoute.IsNetworkReady) Active.Hide();
        }

        public override void Destroy()
        {
            _wantShow = false;
            if (AbAdRoute.IsNetworkReady) Active.Destroy();
        }

        public override void StopAutoRefresh()
        {
            _wantAutoRefreshStopped = true;
            if (AbAdRoute.IsNetworkReady) Active.StopAutoRefresh();
            else WaitForNetwork();
        }

        public override void StartAutoRefresh()
        {
            _wantAutoRefreshStopped = false;
            if (AbAdRoute.IsNetworkReady) Active.StartAutoRefresh();
        }

        public override void UpdatePosition(float x, float y)
        {
            if (AbAdRoute.IsNetworkReady) Active.UpdatePosition(x, y);
        }

        public override Rect GetLayout() => AbAdRoute.IsNetworkReady ? Active.GetLayout() : Rect.zero;

        public override float GetHeight() => Active.GetHeight();

        // The banner's placement is fixed on the ad view at create time (see BannerAdFormat.viewPlacement).
        private void ShowActive() => Active.ShowAd();

        private void WaitForNetwork()
        {
            if (_waitingForNetwork) return;
            _waitingForNetwork = true;
            AbAdRoute.NetworkReady += OnNetworkReady;
        }

        private void OnNetworkReady()
        {
            _waitingForNetwork = false;
            if (_wantAutoRefreshStopped) Active.StopAutoRefresh();
            if (_wantShow) ShowActive();
        }

        // Listeners go to both formats: only the active one ever raises.
        public override void AddRevenueListener(Action<AdRevenueInfo> listener) { if (baseline) baseline.AddRevenueListener(listener); if (metica) metica.AddRevenueListener(listener); }
        public override void RemoveRevenueListener(Action<AdRevenueInfo> listener) { if (baseline) baseline.RemoveRevenueListener(listener); if (metica) metica.RemoveRevenueListener(listener); }
        public override void AddDisplayedListener(Action listener) { if (baseline) baseline.AddDisplayedListener(listener); if (metica) metica.AddDisplayedListener(listener); }
        public override void RemoveDisplayedListener(Action listener) { if (baseline) baseline.RemoveDisplayedListener(listener); if (metica) metica.RemoveDisplayedListener(listener); }
        public override void AddLoadListener(Action<bool> listener) { if (baseline) baseline.AddLoadListener(listener); if (metica) metica.AddLoadListener(listener); }
        public override void RemoveLoadListener(Action<bool> listener) { if (baseline) baseline.RemoveLoadListener(listener); if (metica) metica.RemoveLoadListener(listener); }
    }
}
#endif
