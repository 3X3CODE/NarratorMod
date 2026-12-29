using UnityEngine;

namespace NarratorMod.Assets;

public class PresetAssets
{
    public static AssetBundle AssetBundle { get; set; } = AssetManager.LoadBundle("narrator-mod");

    public static GameObject CreditsMenu { get; set; } = AssetManager.LoadAsset<GameObject>("CreditsScreen", "narrator-mod").DontDestroy().DontUnload();
    public static GameObject CreditsPullerPrefab { get; set; } = AssetManager.LoadAsset<GameObject>("PullerPrefab", "narrator-mod").DontDestroy().DontUnload();
    public static GameObject RadioPrefab { get; set; } = AssetManager.LoadAsset<GameObject>("RadioPrefab", "narrator-mod").DontDestroy().DontUnload();
    public static GameObject SettingsPanelPrefab { get; set; } = AssetManager.LoadAsset<GameObject>("SettingsPanel", "narrator-mod").DontDestroy().DontUnload();
    public static GameObject SubtitlePrefab { get; set; } = AssetManager.LoadAsset<GameObject>("SubtitlesParent", "narrator-mod").DontDestroy().DontUnload();
}