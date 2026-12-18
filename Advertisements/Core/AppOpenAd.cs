#if UNITY_ADVERTISEMENTS
using System;
using UnityEngine;
namespace Unity.Advertisements
{
    public class AppOpenAd : Ad
    {
        [SerializeField] private AppOpenFormat adFormat;

        public override bool IsCanShow() => adFormat.IsReady();

        public void Show(Action onAdDisplayFailed = null, Action onAdHidden = null)
        {
            if (IsRemoveAd) 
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