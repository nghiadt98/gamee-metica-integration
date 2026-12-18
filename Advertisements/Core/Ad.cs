#if UNITY_ADVERTISEMENTS
using SOA;
using UnityEngine;
namespace Unity.Advertisements
{
    public abstract class Ad : SOArchitectureObject, IAd
    {
        [SerializeField] protected BoolVariable isRemoveAd;
        public bool IsRemoveAd => isRemoveAd.Value;
        public abstract bool IsCanShow();
    }
}
#endif