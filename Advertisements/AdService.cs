using SOA;
using System.Collections.Generic;
using Unity.Advertisements;
using UnityEngine;

public class AdService : SOArchitectureMono
{
    [SerializeField] private List<Ad> ads = new List<Ad>();

    public override void Initialize()
    {
        base.Initialize();
        foreach (var ad in ads)
            ad.Initialize();
    }

    public override void CleanUp()
    {
        base.CleanUp();
        foreach (var ad in ads)
            ad.CleanUp();
    }
}