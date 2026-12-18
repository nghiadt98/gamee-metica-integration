#if UNITY_ADVERTISEMENTS
using System;
using UnityEngine;

namespace Unity.Advertisements
{
    public abstract class InterAdFormat : AdFormat
    {
        protected Action _onAdDisplayFailed;
        protected Action _onAdHidden;

        protected virtual void AdDisplayFailed() => _onAdDisplayFailed?.Invoke();
        protected virtual void AdHidden() => _onAdHidden?.Invoke();

        public virtual void ShowAd(Action adDisplayFailed = null, Action adHidden = null) 
        {
            if (!IsReady())
            {
                Debug.Log($"[Max] Interstitial ad is not ready to be shown for ad unit ID: {adUnitId}");
                OnAdNotReady();
            }

            _onAdDisplayFailed = adDisplayFailed;
            _onAdHidden = adHidden;
            Show();
        }
    }
}
#endif