#if UNITY_ADVERTISEMENTS
namespace Unity.Advertisements
{
    /// <summary>Result of an ad network SDK initialization.</summary>
    public readonly struct AdNetworkInitResult
    {
        public readonly bool Success;
        public readonly string Error;
        /// <summary>Metica-only: the SDK's internal user group (null for other networks).</summary>
        public readonly string MeticaUserGroup;
        /// <summary>Metica-only: true when the SDK fell back to a forced holdout.</summary>
        public readonly bool? ForcedHoldout;

        public AdNetworkInitResult(bool success, string error = null, string meticaUserGroup = null, bool? forcedHoldout = null)
        {
            Success = success;
            Error = error;
            MeticaUserGroup = meticaUserGroup;
            ForcedHoldout = forcedHoldout;
        }
    }
}
#endif
