#if UNITY_ADVERTISEMENTS
using SOA;
using System;
using System.Threading;
using Cysharp.Threading.Tasks;
using UnityEngine;
namespace Unity.Advertisements
{
    public abstract class AdFormat : SOArchitectureObject, IAdFormat
    {
#if UNITY_EDITOR
        [SerializeField] protected string adUnitId = "";
#elif UNITY_ANDROID
        [SerializeField] protected string adUnitId = "";
#elif UNITY_IOS
        [SerializeField] protected string adUnitId = "";

#endif

        public string AdUnitID => adUnitId;
        public abstract void Load();
        public abstract bool IsReady();
        public abstract void Show();

        public virtual void OnAdNotReady() => Load();

        // ---- Placement -------------------------------------------------------------------
        // Placement sent to the SDK with the next show (fullscreen formats). Banners use a fixed
        // placement set on the ad view at create time instead (BannerAdFormat.viewPlacement).
        protected string placement;
        public string Placement => placement;
        public virtual void SetPlacement(string value) => placement = value;

        /// <summary>
        /// Applied to placements sent to the SDK (e.g. the AB test adds its group tag). Identity by default,
        /// so formats never need to know about the AB test.
        /// </summary>
        public static Func<string, string> PlacementDecorator;
        protected static string Decorate(string value) => PlacementDecorator != null ? PlacementDecorator(value) : value;

        // ---- Network-agnostic listeners --------------------------------------------------
        // Every network's formats raise these, so game code (tracking, refresh loops) does not
        // need to know which SDK serves the ad.
        private Action<AdRevenueInfo> _revenuePaid;
        private Action _displayed;
        private Action<bool> _loadCompleted;

        public virtual void AddRevenueListener(Action<AdRevenueInfo> listener) => _revenuePaid += listener;
        public virtual void RemoveRevenueListener(Action<AdRevenueInfo> listener) => _revenuePaid -= listener;
        public virtual void AddDisplayedListener(Action listener) => _displayed += listener;
        public virtual void RemoveDisplayedListener(Action listener) => _displayed -= listener;
        /// <summary>Listener gets true when an ad loaded, false when a load failed.</summary>
        public virtual void AddLoadListener(Action<bool> listener) => _loadCompleted += listener;
        public virtual void RemoveLoadListener(Action<bool> listener) => _loadCompleted -= listener;

        protected void RaiseRevenuePaid(AdRevenueInfo info) => _revenuePaid?.Invoke(info);
        protected void RaiseDisplayed() => _displayed?.Invoke();
        protected void RaiseLoadCompleted(bool loaded) => _loadCompleted?.Invoke(loaded);

        // ---- Load retry (exponential backoff) ---------------------------------------------
        // Neither MAX nor MeticaSDK retries a failed fullscreen load, and nothing else reloads an
        // empty format, so a failed load is retried after 2, 4, 8 ... 64 s. Shared by every network's
        // formats, so both AB groups retry identically.
        private const int MaxLoadRetryExponent = 6; // 2^6 = 64 s
        private int _loadRetryAttempt;
        private CancellationTokenSource _loadRetryCts;

        /// <summary>Call when an ad loaded: the next failure starts again at 2 s.</summary>
        protected void ResetLoadRetry()
        {
            _loadRetryAttempt = 0;
            CancelLoadRetry();
        }

        /// <summary>Call when a load failed. At most one retry is pending at a time.</summary>
        protected void ScheduleLoadRetry()
        {
            if (_loadRetryCts != null) return;
            _loadRetryAttempt++;
            double delay = Math.Pow(2, Math.Min(MaxLoadRetryExponent, _loadRetryAttempt));
            Debug.LogWarning($"[Ads] Load failed for ad unit {adUnitId}, retrying in {delay}s (attempt {_loadRetryAttempt})");
            _loadRetryCts = new CancellationTokenSource();
            RetryLoadAsync(TimeSpan.FromSeconds(delay), _loadRetryCts.Token).Forget();
        }

        /// <summary>Call from CleanUp.</summary>
        protected void CancelLoadRetry()
        {
            if (_loadRetryCts == null) return;
            _loadRetryCts.Cancel();
            _loadRetryCts.Dispose();
            _loadRetryCts = null;
        }

        private async UniTaskVoid RetryLoadAsync(TimeSpan delay, CancellationToken token)
        {
            // Realtime: the game may pause with timeScale = 0.
            bool canceled = await UniTask.Delay(delay, DelayType.Realtime, cancellationToken: token)
                .SuppressCancellationThrow();
            if (canceled) return;
            _loadRetryCts?.Dispose();
            _loadRetryCts = null;
            if (!IsReady()) Load();
        }
    }
}
#endif
