#if UNITY_ADVERTISEMENTS && UNITY_MAX
using System;
using UnityEngine;
namespace Unity.Advertisements.Max
{
    [CreateAssetMenu(
    fileName = "max_mrec_ad",
    menuName = AdUtility.AD_MAX_SUBMENU_FORMAT + "MREC")]
    public class MaxMRECAdFormat : MaxBannerAdAdaptiveFormat
    {
        [SerializeField] private bool isAdaptive = false;
        [SerializeField] private MaxSdk.AdViewPosition adPosition = MaxSdk.AdViewPosition.Centered;
        [SerializeField] private Color adBackGroundColor = Color.black;

        internal Action<string, MaxSdk.AdInfo> onAdLoadedEvent;
        internal Action<string, MaxSdk.ErrorInfo> onAdLoadFailedEvent;
        internal Action<string, MaxSdk.AdInfo> onAdClickedEvent;
        internal Action<string, MaxSdk.AdInfo> onAdRevenuePaidEvent;
        internal Action<string, MaxSdk.AdInfo> onAdExpandedEvent;
        internal Action<string, MaxSdk.AdInfo> onAdCollapsedEvent;

        public override void Initialize()
        {
            var adViewConfiguration = new MaxSdk.AdViewConfiguration(adPosition) { IsAdaptive = isAdaptive };
            MaxSdk.CreateMRec(adUnitId, adViewConfiguration);
            MaxSdk.SetBannerBackgroundColor(adUnitId, adBackGroundColor);

            MaxSdkCallbacks.MRec.OnAdLoadedEvent += OnAdLoadedEvent;
            MaxSdkCallbacks.MRec.OnAdLoadFailedEvent += OnAdLoadFailedEvent;
            MaxSdkCallbacks.MRec.OnAdClickedEvent += OnAdClickedEvent;
            MaxSdkCallbacks.MRec.OnAdRevenuePaidEvent += OnAdRevenuePaidEvent;
            MaxSdkCallbacks.MRec.OnAdExpandedEvent += OnAdExpandedEvent;
            MaxSdkCallbacks.MRec.OnAdCollapsedEvent += OnAdCollapsedEvent;
        }

        public override void Load()
        {
            MaxSdk.LoadMRec(adUnitId);
        }

        public override bool IsReady()
        {
            return true;
        }

        public override void Show()
        {
            MaxSdk.ShowMRec(adUnitId);
        }

        public override void Hide()
        {
            MaxSdk.HideMRec(adUnitId);
        }

        public override void Destroy()
        {
            MaxSdk.DestroyMRec(adUnitId);
        }

        public override void StopAutoRefresh()
        {
            MaxSdk.StopMRecAutoRefresh(adUnitId);
        }

        public override void StartAutoRefresh()
        {
            MaxSdk.StartMRecAutoRefresh(adUnitId);
        }

        public override Rect GetLayout()
        {
            return MaxSdk.GetMRecLayout(adUnitId);
        }

        public override float GetHeight()
        {
            return MaxSdkUtils.GetAdaptiveBannerHeight();
        }

        public override void UpdatePosition(float x, float y)
        {
            MaxSdk.UpdateMRecPosition(adUnitId, x, y);
        }

        protected virtual void OnAdLoadedEvent(string adUnitId, MaxSdk.AdInfo adInfo)
        {
            Debug.Log($"[Max] MREC ad loaded for ad unit ID: {adUnitId}");
            onAdLoadedEvent?.Invoke(adUnitId, adInfo);
        }

        protected virtual void OnAdLoadFailedEvent(string adUnitId, MaxSdk.ErrorInfo errorInfo)
        {
            Debug.Log($"[Max] Failed to load MREC ad for ad unit ID: {adUnitId}. Error: {errorInfo.Message} (Code: {errorInfo.Code})");
            onAdLoadFailedEvent?.Invoke(adUnitId, errorInfo);
        }

        protected virtual void OnAdClickedEvent(string adUnitId, MaxSdk.AdInfo adInfo)
        {
            Debug.Log($"[Max] MREC ad clicked for ad unit ID: {adUnitId}");
            onAdClickedEvent?.Invoke(adUnitId, adInfo);
        }

        protected virtual void OnAdRevenuePaidEvent(string adUnitId, MaxSdk.AdInfo adInfo)
        {
            Debug.Log($"[Max] MREC ad revenue paid for ad unit ID: {adUnitId}. Revenue: {adInfo.Revenue} USD");
            onAdRevenuePaidEvent?.Invoke(adUnitId, adInfo);
        }

        protected virtual void OnAdExpandedEvent(string adUnitId, MaxSdk.AdInfo adInfo)
        {
            Debug.Log($"[Max] MREC ad expanded for ad unit ID: {adUnitId}");
            onAdExpandedEvent?.Invoke(adUnitId, adInfo);
        }

        protected virtual void OnAdCollapsedEvent(string adUnitId, MaxSdk.AdInfo adInfo)
        {
            Debug.Log($"[Max] MREC ad collapsed for ad unit ID: {adUnitId}");
            onAdCollapsedEvent?.Invoke(adUnitId, adInfo);
        }
    }
}
#endif