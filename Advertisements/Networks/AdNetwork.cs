#if UNITY_ADVERTISEMENTS
using SOA;
using System;
using System.Collections.Generic;
using UnityEngine;
namespace Unity.Advertisements
{
    public abstract class AdNetwork : SOArchitectureMono, IAdNetwork
    {
        [SerializeField] private List<AdFormat> adFormats = new List<AdFormat>();

        /// <summary>User id handed to the SDK before it initializes (null = SDK default).</summary>
        public string UserId { get; set; }

        /// <summary>Raised once when the SDK finished initializing (success or failure).</summary>
        public event Action<AdNetworkInitResult> InitializeCompleted;
        protected void RaiseInitializeCompleted(AdNetworkInitResult result) => InitializeCompleted?.Invoke(result);

        /// <summary>Lets a selector start this network itself instead of on Start. Call from Awake.</summary>
        public void DisableAutoInitialize() => initOnStart = false;

        protected virtual void OnInitialized()
        {
            foreach (var adFormat in adFormats)
            {
                adFormat.Initialize();
            }
        }

        public override void CleanUp()
        {
            base.CleanUp();
            foreach (var adFormat in adFormats)
            {
                adFormat.CleanUp();
            }
        }
    }
}
#endif