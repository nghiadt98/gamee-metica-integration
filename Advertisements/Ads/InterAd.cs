using SOA;
using System;
using System.Collections;
using Unity.Advertisements;
using UnityEngine;
using UnityEngine.UI;
[CreateAssetMenu(
fileName = "inter_ad",
menuName = AdUtility.AD_SUBMENU + "Inter")]
public class InterAd : InterAdCore
{
    [SerializeField] private IntVariable levelCurrent;
    [SerializeField] private IntVariable levelShow;

    [Header("Native Full Screen Endcard")]
    [SerializeField] private NativeFullScreenAd nativeFullScreenAd;
    [SerializeField] private BoolVariable showNativeFullScreenAfterInter;
    [SerializeField] private IntVariable interCountPerNativeFullScreen;

    [Header("Tracking")]
    [SerializeField] private TrackingAdImpressionAnalytics trackingAdImpressionAnalytics;
    [SerializeField] private IntVariable adImpressionCount;
    [SerializeField] private FloatVariable adTotalRevenue;
    [SerializeField] private TrackingAdjustAnalytics adImpression10ReachedAnalytics;

    private TrackingEnum.EPlacement _placement;
    private TrackingEnum.EAdPlatform _adPlatForm;
    private TrackingEnum.EAdShowType _adShowType;
    private int _interstitialShowCount;
    private bool _interstitialDisplayed;
    private bool _showNativeAfterCurrentInterstitial;
    private bool _preparingInterstitial;
    private bool _endcardSequenceActive;
    private float _previousTimeScale;

    public override bool IsCanShow() => !_preparingInterstitial && base.IsCanShow() &&
        levelShow.Value <= levelCurrent.Value;

    public override void Initialize()
    {
        base.Initialize();
        _interstitialShowCount = interCountPerNativeFullScreen == null
            ? 0
            : interCountPerNativeFullScreen.Value;
            
        _interstitialDisplayed = false;
        _showNativeAfterCurrentInterstitial = false;
        _preparingInterstitial = false;
        _endcardSequenceActive = false;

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
        trackingAdImpressionAnalytics.TrackEvent(info.AdFormat, _adPlatForm.ToString(), info.NetworkName, _placement.ToString(),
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
        _interstitialDisplayed = true;
    }

    public override void CleanUp()
    {
        base.CleanUp();

        adFormat.RemoveRevenueListener(OnAdRevenuePaidEvent);
        adFormat.RemoveDisplayedListener(OnAdDisplayedEvent);

        _interstitialShowCount = 0;
        _interstitialDisplayed = false;
        _showNativeAfterCurrentInterstitial = false;
        _preparingInterstitial = false;
        NativeFullScreenTransitionOverlay.Hide();
        EndEndcardSequence();
    }

    public void Show(TrackingEnum.EPlacement placement, Action onAdDisplayFailed = null, Action onAdHidden = null)
    {
        if (_preparingInterstitial)
        {
            onAdDisplayFailed?.Invoke();
            return;
        }

        _placement = placement;
        adFormat.SetPlacement(placement.ToString());
        _interstitialDisplayed = false;
        _showNativeAfterCurrentInterstitial = ShouldShowNativeFullScreenNext();
        Action displayFailed = () =>
        {
            NativeFullScreenTransitionOverlay.Hide();
            EndEndcardSequence();
            onAdDisplayFailed?.Invoke();
        };
        Action hidden = () => ShowNativeFullScreenEndcard(onAdHidden);

        if (!_showNativeAfterCurrentInterstitial)
        {
            base.Show(displayFailed, hidden);
            return;
        }

        BeginEndcardSequence();
        _preparingInterstitial = true;
        NativeFullScreenTransitionOverlay.ShowBackgroundThen(() =>
        {
            if (!_preparingInterstitial) return;
            _preparingInterstitial = false;
            if (!base.IsCanShow())
            {
                displayFailed();
                return;
            }

            base.Show(displayFailed, hidden);
        });
    }

    private void ShowNativeFullScreenEndcard(Action onCompleted)
    {
        if (!_interstitialDisplayed)
        {
            _showNativeAfterCurrentInterstitial = false;
            NativeFullScreenTransitionOverlay.Hide();
            EndEndcardSequence();
            onCompleted?.Invoke();
            return;
        }

        _interstitialDisplayed = false;
        bool shouldShowNative = _showNativeAfterCurrentInterstitial;
        _showNativeAfterCurrentInterstitial = false;
        if (showNativeFullScreenAfterInter == null || !showNativeFullScreenAfterInter.Value)
        {
            _interstitialShowCount = 0;
            NativeFullScreenTransitionOverlay.Hide();
            EndEndcardSequence();
            onCompleted?.Invoke();
            return;
        }

        _interstitialShowCount++;
        int requiredInterstitialCount = interCountPerNativeFullScreen == null
            ? 0
            : interCountPerNativeFullScreen.Value;
        if (!shouldShowNative || requiredInterstitialCount <= 0 ||
            _interstitialShowCount < requiredInterstitialCount)
        {
            NativeFullScreenTransitionOverlay.Hide();
            EndEndcardSequence();
            onCompleted?.Invoke();
            return;
        }

        if (nativeFullScreenAd == null || !nativeFullScreenAd.IsCanShow())
        {
            NativeFullScreenTransitionOverlay.Hide();
            EndEndcardSequence();
            nativeFullScreenAd?.Load();
            onCompleted?.Invoke();
            return;
        }

        _interstitialShowCount = 0;
        NativeFullScreenTransitionOverlay.BeginTransition();
        nativeFullScreenAd.Show(_placement, onAdDisplayFailed: () =>
        {
            NativeFullScreenTransitionOverlay.Hide();
            _interstitialShowCount = requiredInterstitialCount;
            EndEndcardSequence();
            onCompleted?.Invoke();
        }, onAdHidden: () =>
        {
            NativeFullScreenTransitionOverlay.Hide();
            EndEndcardSequence();
            onCompleted?.Invoke();
        });
    }

    private void BeginEndcardSequence()
    {
        if (_endcardSequenceActive) return;
        _endcardSequenceActive = true;
        _previousTimeScale = Time.timeScale;
        Time.timeScale = 0f;
    }

    private void EndEndcardSequence()
    {
        if (!_endcardSequenceActive) return;
        _endcardSequenceActive = false;
        Time.timeScale = _previousTimeScale;
    }

    private bool ShouldShowNativeFullScreenNext()
    {
        if (showNativeFullScreenAfterInter == null || !showNativeFullScreenAfterInter.Value ||
            nativeFullScreenAd == null || !nativeFullScreenAd.IsCanShow()) return false;

        int requiredInterstitialCount = interCountPerNativeFullScreen == null
            ? 0
            : interCountPerNativeFullScreen.Value;
        return requiredInterstitialCount > 0 && _interstitialShowCount + 1 >= requiredInterstitialCount;
    }
}

internal sealed class NativeFullScreenTransitionOverlay : MonoBehaviour
{
    private static NativeFullScreenTransitionOverlay _instance;
    private CanvasGroup _canvasGroup;
    private float _hideAt;
    private bool _transitionStarted;

    public static void ShowBackground()
    {
        if (_instance == null) Create();
        _instance.gameObject.SetActive(true);
        _instance._canvasGroup.alpha = 1f;
        _instance._transitionStarted = false;
    }

    public static void ShowBackgroundThen(Action onRendered)
    {
        ShowBackground();
        _instance.StartCoroutine(_instance.WaitForRender(onRendered));
    }

    public static void BeginTransition()
    {
        if (_instance == null) Create();
        _instance.gameObject.SetActive(true);
        _instance._canvasGroup.alpha = 1f;
        _instance._transitionStarted = true;
        _instance._hideAt = Time.realtimeSinceStartup + 2f;
    }

    public static void Hide()
    {
        if (_instance == null) return;
        _instance._transitionStarted = false;
        _instance.gameObject.SetActive(false);
    }

    private static void Create()
    {
        var root = new GameObject(nameof(NativeFullScreenTransitionOverlay),
            typeof(RectTransform), typeof(Canvas), typeof(CanvasGroup), typeof(GraphicRaycaster));
        DontDestroyOnLoad(root);

        var canvas = root.GetComponent<Canvas>();
        canvas.renderMode = RenderMode.ScreenSpaceOverlay;
        canvas.sortingOrder = short.MaxValue;

        var background = new GameObject("Background", typeof(RectTransform), typeof(Image));
        background.transform.SetParent(root.transform, false);
        var rectTransform = (RectTransform)background.transform;
        rectTransform.anchorMin = Vector2.zero;
        rectTransform.anchorMax = Vector2.one;
        rectTransform.offsetMin = Vector2.zero;
        rectTransform.offsetMax = Vector2.zero;
        background.GetComponent<Image>().color = Color.black;

        _instance = root.AddComponent<NativeFullScreenTransitionOverlay>();
        _instance._canvasGroup = root.GetComponent<CanvasGroup>();
        _instance._canvasGroup.alpha = 1f;
        _instance._canvasGroup.blocksRaycasts = true;
        root.SetActive(false);
    }

    private void Update()
    {
        if (_transitionStarted && Time.realtimeSinceStartup >= _hideAt) Hide();
    }

    private IEnumerator WaitForRender(Action onRendered)
    {
        Canvas.ForceUpdateCanvases();
        yield return new WaitForEndOfFrame();
        onRendered?.Invoke();
    }

    private void OnApplicationFocus(bool hasFocus)
    {
        if (_transitionStarted && !hasFocus) Hide();
    }
}