using BepInEx;
using BepInEx.Unity.IL2CPP;
using HarmonyLib;
using Il2CppInterop.Runtime.Injection;
using NarratorMod.API;
using NarratorMod.Assets;
using NarratorMod.Components;
using NarratorMod.Components.Settings;
using NarratorMod.Components.Subtitles;
using NarratorMod.Conditions;
using NarratorMod.Credits;
using NarratorMod.Narrators;
using Reactor;
using Reactor.Utilities;

// welcome to narrator mod version 3

// im having an aneurism <33

namespace NarratorMod;

[BepInProcess("Among Us.exe")]
[BepInDependency(ReactorPlugin.Id)]
[BepInPlugin(Id, Name, Version)]
public class NarratorModPlugin : BasePlugin
{
    public const string Id = "com.nm.narratormod";
    public const string Name = "Narrator Mod";
    public const string Version = "1.0.0";

    public static bool IsDevBuild => Version.Contains("dev");

    public static Harmony Harmony { get; } = new(Id);

    public override void Load()
    {
        ClassInjector.RegisterTypeInIl2Cpp<NarrationEntry>();
        
        Harmony.PatchAll();
        AssetManager.LoadBundle("narrator-mod");
        NarratorRegistry.RegisterNarrator(new JacklerNarrator());
        //NarratorRegistry.RegisterNarrator(new TestNarrator());
        ConditionManager.RegisterAllFromAssembly();
        SubtitleRegistry.RegisterAllFromAssembly();
        ReactorCredits.Register(Name, Version, IsDevBuild, ReactorCredits.AlwaysShow);
        
        Log.LogMessage($"{Name} {Version} loaded successfully");
    }

    // only exists to test out my hot reloading tool
    public override bool Unload()
    {
        Harmony.UnpatchSelf();
        NarrationManager.Dispose();
        NarratorRegistry.Dispose();
        AssetManager.Dispose();
        if (SettingsManager.Instance != null) SettingsManager.Instance.Dispose();
        if (SubtitleManager.Instance != null) SubtitleManager.Instance.Dispose();
        SubtitleRegistry.Dispose();
        if (RadioConsole.Instance != null) RadioConsole.Instance.Dispose();
        ConditionManager.Dispose();
        if (CreditsScreenManager.Instance != null) CreditsScreenManager.Instance.Dispose();
        return true;
    }
}
