using System.Collections;
using HarmonyLib;
using Il2CppInterop.Runtime.Attributes;
using BepInEx.Unity.IL2CPP.Utils;
using NarratorMod.Assets;
using NarratorMod.Components;
using UnityEngine;

using Object = 
    UnityEngine.Object;

namespace NarratorMod.Patches;

[HarmonyPatch]
public class DropshipBehaviourPatches
{
    public static Vector3 RadioPosition = new(1.5f, 1.65f, -2f); //Available here for mods that change the lobby!
    [HarmonyPatch(typeof(LobbyBehaviour), nameof(LobbyBehaviour.Start))]
    [HarmonyPostfix]
    public static void LobbyBehaviour_Start_Postfix(LobbyBehaviour __instance)
    {
        var radio = Object.Instantiate(Assets.PresetAssets.RadioPrefab, __instance.transform);
        radio.transform.position = RadioPosition;
        radio.transform.localScale = new(0.1f, 0.1f, 1);
        radio.AddComponent<RadioConsole>();
        __instance.StartCoroutine(SwapLobbyMusic(__instance));
    }

    [HideFromIl2Cpp]
    public static IEnumerator SwapLobbyMusic(LobbyBehaviour instance)
    {
        AudioClip music = AssetManager.LoadAsset<AudioClip>("Lobby Music.mp3");
        instance.DropShipSound = music;
        yield return instance.StartCoroutine(instance.DelayPlayDropshipAmbience());
        SoundManager.Instance.StopNamedSound("MapTheme");
        yield break;
    }
}