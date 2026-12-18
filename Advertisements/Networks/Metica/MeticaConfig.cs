#if UNITY_ADVERTISEMENTS
namespace Unity.Advertisements.Metica
{
    /// <summary>
    /// Metica credentials, shared by MeticaNetwork and the AB Assignment bootstrap
    /// (which must start before any scene loads, so it cannot read scene fields).
    /// TODO: replace the two placeholders with the values from the Metica dashboard.
    /// </summary>
    public static class MeticaConfig
    {
        public const string ApiKey = "YOUR_METICA_API_KEY";
        public const string AppId = "YOUR_METICA_APP_ID";

        public static bool HasCredentials =>
            !ApiKey.StartsWith("YOUR_") && !AppId.StartsWith("YOUR_");
    }
}
#endif
