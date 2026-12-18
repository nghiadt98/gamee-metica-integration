#if UNITY_MAX
using UnityEngine;
namespace Unity.Advertisements.Max
{
    public abstract class MaxBannerAdAdaptiveFormat : BannerAdFormat
    {
        public abstract override void StopAutoRefresh();
        public abstract override void StartAutoRefresh();
    }
}
#endif