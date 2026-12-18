#if UNITY_ADVERTISEMENTS
using System;
using UnityEngine;
namespace Unity.Advertisements
{
    public class RewardAdCore : Ad
    {
        [SerializeField] protected RewardAdFormat adFormat;

        public override bool IsCanShow() => adFormat.IsReady();

        public virtual void Show(Action onAdDisplayed = null, Action onAdReceivedReward = null, Action onAdHidden = null)
        {
            if (IsRemoveAd)
            {
                onAdDisplayed?.Invoke();
                onAdReceivedReward?.Invoke();
                onAdHidden?.Invoke();
                return;
            }

            if (!IsCanShow()) return;
            adFormat.ShowAd(onAdDisplayed, onAdReceivedReward, onAdHidden);
        }
    }
}
#endif