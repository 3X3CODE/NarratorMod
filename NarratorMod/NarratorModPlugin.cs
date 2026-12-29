global using static NarratorMod.Logger;

using System.Runtime.CompilerServices;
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
using Reactor.Utilities;

// welcome to narrator mod version 3

// im having an aneurism <33

namespace NarratorMod;

[BepInProcess("Among Us.exe")]
[BepInDependency("gg.reactor.api", BepInDependency.DependencyFlags.SoftDependency)]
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
        Logger.Init(Log);
        ClassInjector.RegisterTypeInIl2Cpp<NarrationEntry>();
        ClassInjector.RegisterTypeInIl2Cpp<SettingsOption>();
        ClassInjector.RegisterTypeInIl2Cpp<SettingsManager>();
        ClassInjector.RegisterTypeInIl2Cpp<SubtitleManager>();
        ClassInjector.RegisterTypeInIl2Cpp<RadioConsole>(new RegisterTypeOptions
        {
            Interfaces = new[] { typeof(IUsable) }
        });
        ClassInjector.RegisterTypeInIl2Cpp<TransitionBounceDown>();
        ClassInjector.RegisterTypeInIl2Cpp<CreditsScreenPuller>();
        ClassInjector.RegisterTypeInIl2Cpp<CreditsScreenManager>();
        
        Harmony.PatchAll();
        AssetManager.LoadBundle("narrator-mod");
        NarratorRegistry.RegisterNarrator(new JacklerNarrator());
        //NarratorRegistry.RegisterNarrator(new TestNarrator());
        ConditionManager.RegisterAllFromAssembly();
        SubtitleRegistry.RegisterAllFromAssembly();

        bool isReactorLoaded = IL2CPPChainloader.Instance.Plugins.ContainsKey("gg.reactor.api");
        Log.LogInfo($"Is Reactor loaded: {isReactorLoaded}");
        if (isReactorLoaded) RegisterReactorCredits();
        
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
    
    [MethodImpl(MethodImplOptions.NoInlining)]
    private static void RegisterReactorCredits()
    {
        ReactorCredits.Register(Name, Version, IsDevBuild, ReactorCredits.AlwaysShow);
    }
}
