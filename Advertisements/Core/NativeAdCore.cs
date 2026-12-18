#if UNITY_ADVERTISEMENTS
using System;
using UnityEngine;

namespace Unity.Advertisements
{
    [CreateAssetMenu(fileName = "native_ad", menuName = AdUtility.AD_SUBMENU + "Native")]
    public class NativeAdCore : Ad
    {
        [SerializeField] protected NativeAdFormat adFormat;

        public bool IsShowing => adFormat != null && adFormat.IsShowing;
        public override bool IsCanShow() => adFormat != null &&
            (isRemoveAd == null || !isRemoveAd.Value) && adFormat.IsReady() && !IsShowing;

        public override void Initialize()
        {
            base.Initialize();
            isRemoveAd?.RemoveListener(OnRemoveAd);
            isRemoveAd?.AddListener(OnRemoveAd);
        }

        public void Load() => adFormat?.Load();

        public virtual void Show(Action onAdDisplayFailed = null, Action onAdHidden = null)
        {
            if (isRemoveAd != null && isRemoveAd.Value)
            {
                onAdHidden?.Invoke();
                return;
            }

            if (adFormat == null)
            {
                onAdDisplayFailed?.Invoke();
                return;
            }

            adFormat.ShowAd(onAdDisplayFailed, onAdHidden);
        }

        public void Hide() => adFormat?.Hide();
        public void Destroy() => adFormat?.Destroy();
        public void UpdatePosition(float x, float y) => adFormat?.UpdatePosition(x, y);

        private void OnRemoveAd(bool removed)
        {
            if (removed) Hide();
        }

        public override void CleanUp()
        {
            isRemoveAd?.RemoveListener(OnRemoveAd);
            Destroy();
            base.CleanUp();
        }
    }
}
#endif
