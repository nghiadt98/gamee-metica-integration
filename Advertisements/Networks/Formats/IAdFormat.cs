#if UNITY_ADVERTISEMENTS
namespace Unity.Advertisements
{
    public interface IAdFormat
    {
        string AdUnitID { get; }
        void Initialize();
        bool IsReady();
        void Show();
    }
}
#endif