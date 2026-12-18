#if UNITY_ADVERTISEMENTS
using System;
using UnityEngine;

namespace Unity.Advertisements.AB
{
    /// <summary>
    /// Interstitial format that forwards to the baseline (MAX) or Metica format, depending on
    /// this session's AB route. Point the game's InterAd asset at this one.
    /// </summary>
    [CreateAssetMenu(
    fileName = "ab_inter_format",
    menuName = AdUtility.AD_AB_SUBMENU_FORMAT + "Inter")]
    public class AbInterAdFormat : InterAdFormat
    {
        [SerializeField] private InterAdFormat baseline;
        [SerializeField] private InterAdFormat metica;

        private InterAdFormat Active => AbAdRoute.RunMetica && metica != null ? metica : baseline;

        public override void Load()
        {
            if (AbAdRoute.IsNetworkReady) Active.Load();
        }

        public override bool IsReady() => AbAdRoute.IsNetworkReady && Active.IsReady();

        public override void Show() => Active.Show();

        public override void OnAdNotReady()
        {
            if (AbAdRoute.IsNetworkReady) Active.OnAdNotReady();
        }

        public override void ShowAd(Action adDisplayFailed = null, Action adHidden = null)
        {
            Active.SetPlacement(AbAdRoute.Tag(placement));
            Active.ShowAd(adDisplayFailed, adHidden);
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
