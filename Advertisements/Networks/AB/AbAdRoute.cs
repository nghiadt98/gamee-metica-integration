#if UNITY_ADVERTISEMENTS
using System;
using AB.Assignment;
using Unity.Advertisements.Metica;
using UnityEngine;

namespace Unity.Advertisements.AB
{
    /// <summary>
    /// Session-wide state of the Metica vs Baseline (own MAX) AB test.
    /// The route is decided once per session by AbAdNetworkSelector and never changes after.
    /// </summary>
    public static class AbAdRoute
    {
        /// <summary>True once the selector has read ABAssignment.Current for this session.</summary>
        public static bool IsDecided { get; private set; }
        /// <summary>True when this session runs MeticaSDK; false = Baseline / unassigned / kill switch (own MAX).</summary>
        public static bool RunMetica { get; private set; }
        /// <summary>True once the chosen network finished initializing and its formats exist.</summary>
        public static bool IsNetworkReady { get; private set; }
        public static event Action NetworkReady;

        /// <summary>True once the Firebase Remote Config result (success or failure) was reported.</summary>
        public static bool IsRemoteConfigReported { get; private set; }

        // App start, before any scene: the only setup call the package needs.
        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
        private static void InitializeAssignment()
        {
            IsDecided = false;
            RunMetica = false;
            IsNetworkReady = false;
            IsRemoteConfigReported = false;
            NetworkReady = null;
            AdFormat.PlacementDecorator = null;

            if (!MeticaConfig.HasCredentials)
                Debug.LogWarning("[ABAssignment] Metica App ID / API key are placeholders (MeticaConfig.cs): events will be rejected.");
            try
            {
                ABAssignment.Initialize(new ABAssignmentOptions(MeticaConfig.AppId, MeticaConfig.ApiKey));
            }
            catch (Exception e)
            {
                Debug.LogError($"[ABAssignment] Initialize failed: {e.Message}");
            }
        }

        /// <summary>Report the Firebase fetch result to the package. Main thread, before other RC handlers.</summary>
        public static void ReportRemoteConfig(RemoteConfigStatus status, string valueOrNull, string errorOrNull)
        {
            ABAssignment.ReportRemoteConfig(status, valueOrNull, errorOrNull);
            IsRemoteConfigReported = true;
        }

        /// <summary>
        /// Placement tagged with this session's group (metica|x, baseline|x, unassigned|x; empty gives group|none).
        /// Returned untagged before the group is decided, because tagging would lock the group early.
        /// </summary>
        public static string Tag(string placement)
        {
            if (!IsDecided) return placement;
            return ABAssignment.TagPlacement(placement);
        }

        internal static void Decide(bool runMetica)
        {
            if (IsDecided) return;
            IsDecided = true;
            RunMetica = runMetica;
            // Every placement the formats send from now on carries this session's group tag.
            AdFormat.PlacementDecorator = Tag;
        }

        internal static void MarkNetworkReady()
        {
            if (IsNetworkReady) return;
            IsNetworkReady = true;
            var handler = NetworkReady;
            NetworkReady = null;
            handler?.Invoke();
        }
    }
}
#endif
