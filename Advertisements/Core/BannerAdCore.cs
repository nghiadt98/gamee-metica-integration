#if UNITY_ADVERTISEMENTS
using UnityEngine;
namespace Unity.Advertisements
{
    public class BannerAdCore : Ad
    {
        [SerializeField] protected BannerAdFormat adFormat;
        public override bool IsCanShow() => adFormat.IsReady();
        protected bool _isShowed = false;

        public bool IsShowed => _isShowed;
        public virtual void Show()
        {
            if (IsRemoveAd) return;
            if (!IsCanShow()) return;
            adFormat.ShowAd();
            _isShowed = true;
        }
        public virtual void Destroy()
        {
            adFormat.Destroy();
            _isShowed = false;
        }
        public virtual void Hide()
        {
            adFormat.Hide();
            _isShowed = false;
        }
        public virtual void UpdatePosition(float x, float y)
        {
            adFormat.UpdatePosition(x, y);
        }

        public virtual Rect GetLayout()
        {
            return adFormat.GetLayout();
        }

        public virtual float GetHeight()
        {
            return adFormat.GetHeight();
        }
    }
}
#endif