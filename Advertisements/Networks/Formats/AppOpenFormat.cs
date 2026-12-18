#if UNITY_ADVERTISEMENTS
using System;
using UnityEngine;

namespace Unity.Advertisements
{
    public abstract class AppOpenFormat : AdFormat
    {
        protected Action _onAdDisplayFailed;
        protected Action _onAdHidden;

        protected virtual void AdDisplayFailed() => _onAdDisplayFailed?.Invoke();
        protected virtual void AdHidden() => _onAdHidden?.Invoke();

        public virtual void ShowAd(Action adDisplayFailed = null, Action adHidden = null)
        {
            if (!IsReady())
            {
                Debug.Log($"[Max] App Open ad is not ready for ad unit ID: {adUnitId}");
                OnAdNotReady();
                return;
            }

            _onAdDisplayFailed = adDisplayFailed;
            _onAdHidden = adHidden;
            Show();
        }
    }
}
#endif