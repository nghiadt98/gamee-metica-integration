using DG.Tweening;
using SOA;
using System;
using System.Collections;
using Unity.Advertisements;
using UnityEngine;
[CreateAssetMenu(
fileName = "banner_ad",
menuName = AdUtility.AD_SUBMENU + "Banner")]
public class BannerAd : BannerAdCore
{
    [Header("Config")]
    [SerializeField] private IntVariable timeRefresh;

    [Header("Tracking")]
    [SerializeField] private TrackingAdImpressionAnalytics trackingAdImpressionAnalytics;
    [SerializeField] private TrackingAdBannerImpressionRemoteAnalytics trackingAdBannerImpressionRemoteAnalytics;
    [SerializeField] private IntVariable adImpressionCount;
    [SerializeField] private FloatVariable adTotalRevenue;
    [SerializeField] private TrackingAdjustAnalytics adImpression10ReachedAnalytics;

    private TrackingEnum.EPlacement _placement;
    private TrackingEnum.EAdPlatform _adPlatForm;
    private bool _isCanRefresh;
    private Coroutine _coroutineRefreshAd;

    public bool IsAutoRefresh => timeRefresh.Value <= 0;

    public string BannerRefreshType => (timeRefresh != null && !IsAutoRefresh) ? $"refresh_in_{timeRefresh}_seconds" : "auto_refresh";

    public override void Initialize()
    {
        base.Initialize();

        isRemoveAd?.AddListener(OnRemoveAd);

        // MAX and MeticaSDK (which mediates MAX) both report as the max platform.
        _adPlatForm = TrackingEnum.EAdPlatform.max;
        adFormat.AddRevenueListener(OnAdRevenuePaidEvent);
        adFormat.AddLoadListener(OnAdLoadCompleted);

        _isCanRefresh = false;
        UpdateRefreshAd();
    }

    // Metica delivers revenue on its native thread: Adjust right away, Unity-side work on the main thread.
    protected void OnAdRevenuePaidEvent(AdRevenueInfo info)
    {
        AdjustLog.TrackAdRevenue(info.Revenue, info.NetworkName, info.AdUnitId,
            info.AdFormat, _adPlatForm.ToString());
        App.ExecuteOnMainThread(() => TrackRevenueOnMainThread(info));
    }

    private void TrackRevenueOnMainThread(AdRevenueInfo info)
    {
        trackingAdImpressionAnalytics.TrackEvent(info.AdFormat, _adPlatForm.ToString(), info.NetworkName, _placement.ToString(),
            (int)TrackingEnum.EAdShowType.success, info.Revenue);

        trackingAdBannerImpressionRemoteAnalytics.TrackEvent(info.AdFormat, _adPlatForm.ToString(), info.NetworkName, _placement.ToString(),
            (int)TrackingEnum.EAdShowType.success, info.Revenue, BannerRefreshType);

        adTotalRevenue.Value += (float)info.Revenue;
        adImpressionCount.Value++;
        if (adImpressionCount % 10 == 0)
        {
            //AdjustLog.TrackEvent("3esq4b");
            adImpression10ReachedAnalytics.TrackEvent(0);
        }
    }

    // Loaded or failed: either way the next timed refresh may load again.
    protected void OnAdLoadCompleted(bool loaded)
    {
        _isCanRefresh = true;
    }

    private IEnumerator RefreshBannerRoutine()
    {
        while (true)
        {
            if (!IsRemoveAd && _isCanRefresh)
            {
                _isCanRefresh = false;
                adFormat.Load();
            }

            yield return new WaitForSeconds(timeRefresh);
        }
    }

    private void UpdateRefreshAd() 
    {
        StopRefreshAd();

        if (!IsAutoRefresh)
        {
            adFormat.StopAutoRefresh();
            _isCanRefresh = true;
            _coroutineRefreshAd = App.StartRoutine(RefreshBannerRoutine());
        }
    }

    public override void CleanUp()
    {
        base.CleanUp();

        adFormat.RemoveRevenueListener(OnAdRevenuePaidEvent);
        adFormat.RemoveLoadListener(OnAdLoadCompleted);

        StopRefreshAd();
        isRemoveAd?.RemoveListener(OnRemoveAd);
    }

    private void OnRemoveAd(bool isRemoveAd) 
    {
        if (IsRemoveAd && _isShowed) Destroy();
    }

    private void StopRefreshAd() 
    {
        if (_coroutineRefreshAd != null)
        {
            App.StopRoutine(_coroutineRefreshAd);
            _coroutineRefreshAd = null;
        }
    }

    public void Show(TrackingEnum.EPlacement placement)
    {
        _placement = placement;
        base.Show();
        UpdateRefreshAd();
    }

    public override void Hide()
    {
        base.Hide();
        StopRefreshAd();
    }

    public override void Destroy()
    {
        base.Destroy();
        StopRefreshAd();
    }

    private void Delay(Action actionComplete = null, float time = 0.1f, bool isIgnoreTimeScale = false)
    {
        DOVirtual.DelayedCall(time, () => actionComplete?.Invoke(), isIgnoreTimeScale);
    }
}