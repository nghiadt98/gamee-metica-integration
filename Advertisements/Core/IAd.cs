#if UNITY_ADVERTISEMENTS
namespace Unity.Advertisements 
{
    public interface IAd
    {
        void Initialize();
        bool IsCanShow();
        bool IsRemoveAd { get; }
    }
}
#endif