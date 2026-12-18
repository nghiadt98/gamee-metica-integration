#if UNITY_ADVERTISEMENTS
using System;
using UnityEngine;
namespace Unity.Advertisements
{
    public class InterAdCore : Ad
    {
        [SerializeField] protected InterAdFormat adFormat;

        public override bool IsCanShow() => adFormat.IsReady();

        public virtual void Show(Action onAdDisplayFailed = null, Action onAdHidden = null)
        {
            if(IsRemoveAd) 
            {
                onAdHidden?.Invoke();
                return;
            }

            if(!IsCanShow()) return;
            adFormat.ShowAd(onAdDisplayFailed, onAdHidden);
        }
    }
}
#endif