using DG.Tweening;
using SOA;
using System;
using Unity.Advertisements;
using UnityEngine;
[CreateAssetMenu(
fileName = "max_reward_ad",
menuName = AdUtility.AD_SUBMENU + "Reward")]
public class RewardAd : RewardAdCore
{
    [Header("Tracking")]
    [SerializeField] private TrackingAdImpressionAnalytics trackingAdImpressionAnalytics;
    [SerializeField] private IntVariable adImpressionCount;
    [SerializeField] private FloatVariable adTotalRevenue;
    [SerializeField] private TrackingAdjustAnalytics rewardAdImpressionAnalytics;
    [SerializeField] private TrackingAdjustAnalytics adImpression10ReachedAnalytics;

    [Header("Noel Mission")]
    [SerializeField] private MissionVariable watchAdMission;

    private string _placement;
    private TrackingEnum.EAdPlatform _adPlatForm;
    private TrackingEnum.EAdShowType _adShowType;

    public override void Initialize()
    {
        base.Initialize();

        // MAX and MeticaSDK (which mediates MAX) both report as the max platform.
        _adPlatForm = TrackingEnum.EAdPlatform.max;
        adFormat.AddRevenueListener(OnAdRevenuePaidEvent);
        adFormat.AddDisplayedListener(OnAdDisplayedEvent);
    }

    // May run on an SDK background thread (fullscreen revenue on both MAX and Metica):
    // Adjust is reported right away, everything touching Unity objects runs on the main thread.
    protected void OnAdRevenuePaidEvent(AdRevenueInfo info)
    {
        AdjustLog.TrackAdRevenue(info.Revenue, info.NetworkName, info.AdUnitId,
            info.AdFormat, _adPlatForm.ToString());
        App.ExecuteOnMainThread(() => TrackRevenueOnMainThread(info));
    }

    private void TrackRevenueOnMainThread(AdRevenueInfo info)
    {
        _adShowType = TrackingEnum.EAdShowType.success;

        //AdjustLog.TrackEvent("8es3tv", adInfo.Revenue, "USD");
        rewardAdImpressionAnalytics.TrackEvent(info.Revenue);

        trackingAdImpressionAnalytics.TrackEvent(info.AdFormat, _adPlatForm.ToString(), info.NetworkName, _placement,
            (int)_adShowType, info.Revenue);

        adTotalRevenue.Value += (float)info.Revenue;
        adImpressionCount.Value++;
        if (adImpressionCount % 10 == 0)
        {
            //AdjustLog.TrackEvent("3esq4b");
            adImpression10ReachedAnalytics.TrackEvent(0);
        }
    }

    protected void OnAdDisplayedEvent()
    {
        _adShowType = TrackingEnum.EAdShowType.success;
    }

    public override void CleanUp()
    {
        base.CleanUp();

        adFormat.RemoveRevenueListener(OnAdRevenuePaidEvent);
        adFormat.RemoveDisplayedListener(OnAdDisplayedEvent);
    }

    public void Show(TrackingEnum.EPlacement placement, Action onAdDisplayed = null, Action onAdReceivedReward = null, Action onAdHidden = null)
    {
        Show(placement.ToString(), onAdDisplayed, onAdReceivedReward, onAdHidden);
    }

    public void Show(string placement, Action onAdDisplayed = null, Action onAdReceivedReward = null, Action onAdHidden = null)
    {
        _placement = placement;
        adFormat.SetPlacement(placement);

        Action deferredReward = null;
        deferredReward = () =>
        {
            Delay(actionComplete: () =>
            {
                watchAdMission?.Add(1);
                onAdReceivedReward?.Invoke();
            }, isIgnoreTimeScale: true);
        };

        base.Show(onAdDisplayed, deferredReward, onAdHidden);
    }

    private void Delay(Action actionComplete = null, float time = 0.1f, bool isIgnoreTimeScale = false) 
    {
        DOVirtual.DelayedCall(time, () => actionComplete?.Invoke(), isIgnoreTimeScale);
    }
}