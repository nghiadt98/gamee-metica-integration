#if UNITY_ADVERTISEMENTS && UNITY_MAX
using System.IO;
using Unity.Advertisements;
using Unity.Advertisements.AB;
using Unity.Advertisements.Max;
using Unity.Advertisements.Metica;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;

/// <summary>
/// One-click wiring of the Metica network and the AB format routers.
/// Safe to run more than once: existing assets and components are reused.
/// Menu: Tools/Ads/Setup Metica AB Ads. Batch: -executeMethod AbAdsSetup.Run
/// </summary>
public static class AbAdsSetup
{
    private const string MaxFormatDir = "Assets/Core/Foundation/Ads/Max/Format";
    private const string MeticaFormatDir = "Assets/Core/Foundation/Ads/Metica/Format";
    private const string AbFormatDir = "Assets/Core/Foundation/Ads/AB/Format";
    private const string FoundationAdDir = "Assets/Core/Foundation/Ads/Variables";
    private const string ServicesScene = "Assets/_Root/Game/Services/Scene/services.unity";
    private const string AppLovinSettingsPath = "Assets/MaxSdk/Resources/AppLovinSettings.asset";

    [MenuItem("Tools/Ads/Setup Metica AB Ads")]
    public static void Run()
    {
        var maxInter = Load<MaxInterAdFormat>($"{MaxFormatDir}/max_inter_ad_format.asset");
        var maxReward = Load<MaxRewardAdFormat>($"{MaxFormatDir}/max_reward_ad_format.asset");
        var maxBanner = Load<MaxBannerAdFormat>($"{MaxFormatDir}/max_banner_format.asset");

        // 1. Metica formats: same ad units and settings as the MAX ones.
        var meticaInter = CreateOrLoad<MeticaInterAdFormat>($"{MeticaFormatDir}/metica_inter_ad_format.asset");
        CopyAdUnit(maxInter, meticaInter, "metica_inter_ad");

        var meticaReward = CreateOrLoad<MeticaRewardAdFormat>($"{MeticaFormatDir}/metica_reward_ad_format.asset");
        CopyAdUnit(maxReward, meticaReward, "metica_reward_ad");
        CopyProperties(maxReward, meticaReward, "isLoadAdWhenFailed", "isLoadAdWhenHidden");

        var meticaBanner = CreateOrLoad<MeticaBannerAdFormat>($"{MeticaFormatDir}/metica_banner_format.asset");
        CopyAdUnit(maxBanner, meticaBanner, "metica_banner_ad");
        CopyProperties(maxBanner, meticaBanner, "isAdaptive", "adBackGroundColor");
        CopyBannerPosition(maxBanner, meticaBanner);

        // 2. AB routers: baseline = MAX, metica = Metica.
        var abInter = CreateOrLoad<AbInterAdFormat>($"{AbFormatDir}/ab_inter_ad_format.asset");
        SetRouter(abInter, maxInter, meticaInter, "ab_inter_ad");
        var abReward = CreateOrLoad<AbRewardAdFormat>($"{AbFormatDir}/ab_reward_ad_format.asset");
        SetRouter(abReward, maxReward, meticaReward, "ab_reward_ad");
        var abBanner = CreateOrLoad<AbBannerAdFormat>($"{AbFormatDir}/ab_banner_format.asset");
        SetRouter(abBanner, maxBanner, meticaBanner, "ab_banner_ad");

        // 3. The game's ads use the routers.
        Repoint($"{FoundationAdDir}/inter_ad.asset", maxInter, abInter);
        Repoint($"{FoundationAdDir}/reward_ad.asset", maxReward, abReward);
        Repoint($"{FoundationAdDir}/banner_ad.asset", maxBanner, abBanner);

        AssetDatabase.SaveAssets();

        // 4. Services scene: MeticaNetwork + selector next to MaxNetwork.
        SetupScene(meticaInter, meticaReward, meticaBanner);

        Debug.Log("[AbAdsSetup] Done.");
    }

    private static void SetupScene(params AdFormat[] meticaFormats)
    {
        var scene = EditorSceneManager.OpenScene(ServicesScene, OpenSceneMode.Single);
        var maxNetwork = Object.FindFirstObjectByType<MaxNetwork>(FindObjectsInactive.Include);
        if (maxNetwork == null) throw new System.Exception("[AbAdsSetup] MaxNetwork not found in services scene.");
        var go = maxNetwork.gameObject;

        var meticaNetwork = go.GetComponent<MeticaNetwork>();
        if (meticaNetwork == null) meticaNetwork = go.AddComponent<MeticaNetwork>();
        var meticaSo = new SerializedObject(meticaNetwork);
        meticaSo.FindProperty("id").stringValue = "metica";
        meticaSo.FindProperty("initOnStart").boolValue = false;
        var formats = meticaSo.FindProperty("adFormats");
        formats.arraySize = meticaFormats.Length;
        for (int i = 0; i < meticaFormats.Length; i++)
            formats.GetArrayElementAtIndex(i).objectReferenceValue = meticaFormats[i];
        meticaSo.FindProperty("maxSdkKey").stringValue = ReadMaxSdkKey();
        var maxSo = new SerializedObject(maxNetwork);
        meticaSo.FindProperty("isShowMediationDebugger").boolValue = maxSo.FindProperty("isShowMediationDebugger").boolValue;
        meticaSo.FindProperty("isTestDevice").boolValue = maxSo.FindProperty("isTestDevice").boolValue;
        meticaSo.ApplyModifiedPropertiesWithoutUndo();

        maxSo.FindProperty("initOnStart").boolValue = false;
        maxSo.ApplyModifiedPropertiesWithoutUndo();

        var selector = go.GetComponent<AbAdNetworkSelector>();
        if (selector == null) selector = go.AddComponent<AbAdNetworkSelector>();
        var selectorSo = new SerializedObject(selector);
        selectorSo.FindProperty("id").stringValue = "ab_ad_network_selector";
        selectorSo.FindProperty("baselineNetwork").objectReferenceValue = maxNetwork;
        selectorSo.FindProperty("meticaNetwork").objectReferenceValue = meticaNetwork;
        selectorSo.FindProperty("remoteConfigTimeout").floatValue = 5f;
        selectorSo.ApplyModifiedPropertiesWithoutUndo();

        EditorSceneManager.MarkSceneDirty(scene);
        EditorSceneManager.SaveScene(scene);
    }

    private static string ReadMaxSdkKey()
    {
        var settings = AssetDatabase.LoadAssetAtPath<ScriptableObject>(AppLovinSettingsPath);
        var key = settings != null ? new SerializedObject(settings).FindProperty("sdkKey")?.stringValue : null;
        if (string.IsNullOrEmpty(key)) Debug.LogWarning("[AbAdsSetup] MAX SDK key not found; set it on MeticaNetwork.");
        return key ?? "";
    }

    private static T Load<T>(string path) where T : Object
    {
        var asset = AssetDatabase.LoadAssetAtPath<T>(path);
        if (asset == null) throw new System.Exception($"[AbAdsSetup] Missing asset {path}");
        return asset;
    }

    private static T CreateOrLoad<T>(string path) where T : ScriptableObject
    {
        var asset = AssetDatabase.LoadAssetAtPath<T>(path);
        if (asset != null) return asset;
        Directory.CreateDirectory(Path.GetDirectoryName(path));
        AssetDatabase.Refresh();
        asset = ScriptableObject.CreateInstance<T>();
        AssetDatabase.CreateAsset(asset, path);
        return asset;
    }

    private static void CopyAdUnit(Object from, Object to, string id)
    {
        var src = new SerializedObject(from);
        var dst = new SerializedObject(to);
        dst.FindProperty("adUnitId").stringValue = src.FindProperty("adUnitId").stringValue;
        var idProp = dst.FindProperty("id");
        if (idProp != null) idProp.stringValue = id;
        dst.ApplyModifiedPropertiesWithoutUndo();
    }

    private static void CopyProperties(Object from, Object to, params string[] names)
    {
        var src = new SerializedObject(from);
        var dst = new SerializedObject(to);
        foreach (var name in names) dst.CopyFromSerializedProperty(src.FindProperty(name));
        dst.ApplyModifiedPropertiesWithoutUndo();
    }

    private static void CopyBannerPosition(MaxBannerAdFormat from, MeticaBannerAdFormat to)
    {
        var src = new SerializedObject(from).FindProperty("adPosition");
        var name = src.enumNames[src.enumValueIndex];
        var dst = new SerializedObject(to);
        var prop = dst.FindProperty("adPosition");
        int index = System.Array.IndexOf(prop.enumNames, name);
        if (index < 0) { Debug.LogWarning($"[AbAdsSetup] Banner position {name} has no Metica equivalent; kept default."); return; }
        prop.enumValueIndex = index;
        dst.ApplyModifiedPropertiesWithoutUndo();
    }

    private static void SetRouter(Object router, Object baseline, Object metica, string id)
    {
        var so = new SerializedObject(router);
        so.FindProperty("baseline").objectReferenceValue = baseline;
        so.FindProperty("metica").objectReferenceValue = metica;
        var idProp = so.FindProperty("id");
        if (idProp != null) idProp.stringValue = id;
        so.ApplyModifiedPropertiesWithoutUndo();
    }

    private static void Repoint(string adPath, Object from, Object to)
    {
        var ad = Load<ScriptableObject>(adPath);
        var so = new SerializedObject(ad);
        var prop = so.FindProperty("adFormat");
        if (prop.objectReferenceValue == to) return;
        if (prop.objectReferenceValue != from)
        {
            Debug.LogWarning($"[AbAdsSetup] {adPath} does not use {from.name}; left unchanged.");
            return;
        }
        prop.objectReferenceValue = to;
        so.ApplyModifiedPropertiesWithoutUndo();
    }
}
#endif
