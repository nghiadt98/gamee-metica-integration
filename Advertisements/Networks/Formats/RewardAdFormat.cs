#if UNITY_ADVERTISEMENTS
using System;
using UnityEngine;

namespace Unity.Advertisements
{
    public abstract class RewardAdFormat : AdFormat
    {
        [SerializeField] protected bool isLoadAdWhenFailed = true;
        [SerializeField] protected bool isLoadAdWhenHidden = true;

        protected Action _onAdLoadFailed;
        protected Action _onAdDisplayed;
        protected Action _onAdReceived;
        protected Action _onAdHidden;

        protected virtual void AdLoadFailed() => _onAdLoadFailed?.Invoke();
        protected virtual void AdDisplayed() => _onAdDisplayed?.Invoke();
        protected virtual void AdReceivedReward() => _onAdReceived?.Invoke();
        protected virtual void AdHidden() => _onAdHidden?.Invoke();

        public virtual void ShowAd(Action adDisplayed = null, Action adReceivedReward = null, Action adHidden = null)
        {
            if (!IsReady()) 
            {
                Debug.Log($"[Max] Reward ad is not ready to be shown for ad unit ID: {adUnitId}");
                OnAdNotReady();
                return;
            }

            _onAdDisplayed = adDisplayed;
            _onAdReceived = adReceivedReward;
            _onAdHidden = adHidden;
            Show();
        }
    }
}
#endif