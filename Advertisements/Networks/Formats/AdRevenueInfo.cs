#if UNITY_ADVERTISEMENTS
namespace Unity.Advertisements
{
    /// <summary>
    /// Network-agnostic revenue data raised by every ad format (MAX, Metica, ...),
    /// so tracking code does not need to know which SDK served the ad.
    /// </summary>
    public readonly struct AdRevenueInfo
    {
        public readonly double Revenue;
        public readonly string NetworkName;
        public readonly string AdUnitId;
        public readonly string AdFormat;
        public readonly string Placement;

        public AdRevenueInfo(double revenue, string networkName, string adUnitId, string adFormat, string placement)
        {
            Revenue = revenue;
            NetworkName = networkName;
            AdUnitId = adUnitId;
            AdFormat = adFormat;
            Placement = placement;
        }
    }
}
#endif
