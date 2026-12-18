using SOA;
using System;
using UnityEngine;

public class GamePlayAdsExample : SOArchitectureMono
{
    [SerializeField] private IntVariable replayToShowInterCount;
    [SerializeField] private IntVariable timeNextShowInterWhenReplayCount;
    [Header("Ads")]
    [SerializeField] private BannerAd bannerAd;
    [SerializeField] private InterAd interAd;
    [SerializeField] private RewardAd rewardAd;

    [Header("Events")]
    [SerializeField] private GameEvent onHideBannerAd;
    [SerializeField] private GameEvent onShowBannerAd;


    private int _replayCheckCount = 0;
    private DateTime _timeShowInterWhenReplay = DateTime.MinValue;

    public override void Initialize()
    {
        base.Initialize();

        _replayCheckCount = 0;
        ShowBannerAd();

        onHideBannerAd?.AddListener(HideBannerAd);
        onShowBannerAd?.AddListener(ShowBannerAd);
    }

    public override void CleanUp()
    {
        base.CleanUp();
        onHideBannerAd?.RemoveListener(HideBannerAd);
        onShowBannerAd?.RemoveListener(ShowBannerAd);
    }

    public void OnReplayLevel()
    {
        if(interAd && interAd.IsCanShow()) 
        {
            _timeShowInterWhenReplay = DateTime.Now;
            interAd?.Show(TrackingEnum.EPlacement.gameplay);
            _replayCheckCount = 0;
        }
    }
    
    public void OnWatchAdClick() 
    {
        rewardAd?.Show(TrackingEnum.EPlacement.win_extra_reward, onAdReceivedReward: () =>
        {
           // action complete with onAdReceivedReward
        }, onAdHidden: () =>
        {
            //action hidden
        });
    }

    public void OnBackHome() 
    {
        HideBannerAd();
    }

    public void ShowBannerAd() { bannerAd?.Show(TrackingEnum.EPlacement.gameplay); }
    public void HideBannerAd() { bannerAd?.Hide(); }
}