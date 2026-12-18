#if UNITY_ADVERTISEMENTS 
using UnityEngine;

namespace Unity.Advertisements
{
    public abstract class BannerAdFormat : AdFormat
    {
        [Tooltip("Placement set on the ad view right after it is created; every refresh reports it.")]
        [SerializeField] protected string viewPlacement = "banner";

        /// <summary>The ad view's placement as sent to the SDK (decorated, e.g. "metica|banner").</summary>
        protected string ViewPlacement => Decorate(viewPlacement);

        public abstract void Hide();
        public abstract void Destroy();
        public abstract void UpdatePosition(float x, float y);
        public abstract Rect GetLayout();
        public abstract float GetHeight();
        public virtual void StopAutoRefresh() { }
        public virtual void StartAutoRefresh() { }
        public virtual void ShowAd()
        {
            Show();
        }
    }
}
#endif