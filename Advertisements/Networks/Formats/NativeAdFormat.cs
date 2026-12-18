#if UNITY_ADVERTISEMENTS
using System;

namespace Unity.Advertisements
{
    public abstract class NativeAdFormat : AdFormat
    {
        private Action _onAdHidden;

        public bool IsShowing { get; protected set; }
        public abstract void Hide();
        public abstract void Destroy();
        public abstract void UpdatePosition(float x, float y);

        public virtual void ShowAd(Action adDisplayFailed = null, Action adHidden = null)
        {
            if (IsShowing)
            {
                adDisplayFailed?.Invoke();
                return;
            }

            if (!IsReady())
            {
                OnAdNotReady();
                adDisplayFailed?.Invoke();
                return;
            }

            bool hiddenDuringShow = false;
            _onAdHidden = () =>
            {
                hiddenDuringShow = true;
                adHidden?.Invoke();
            };
            Show();
            if (!IsShowing && !hiddenDuringShow)
            {
                _onAdHidden = null;
                adDisplayFailed?.Invoke();
            }
        }

        protected void AdHidden()
        {
            IsShowing = false;
            var callback = _onAdHidden;
            _onAdHidden = null;
            callback?.Invoke();
        }
    }
}
#endif
