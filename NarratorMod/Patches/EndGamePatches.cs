/*using System.Collections;
using HarmonyLib;
using Il2CppInterop.Runtime.Attributes;
using NarratorMod.Assets;
using NarratorMod.Components.Subtitles;
using BepInEx.Unity.IL2CPP.Utils;
using PowerTools;
using UnityEngine;
using Object = UnityEngine.Object;

namespace NarratorMod.Patches;

[HarmonyPatch]
public class EndGamePatches
{
    private static AudioClip? _endGameAudio;
    private static SpriteAnim? _jacklerAnim;
    private static SpriteAnim? _playerAnim;
    private static SpriteAnim? _realJacklerAnim;
    
    [HarmonyPatch(typeof(EndGameManager), nameof(EndGameManager.Start))]
    [HarmonyPostfix]
    public static void SetupEndgamePatch(EndGameManager __instance)
    {
        PoolablePlayer[] allPlayers = __instance.transform.GetComponentsInChildren<PoolablePlayer>();
        foreach(var dummy in allPlayers) dummy.gameObject.SetActive(false);

        GameObject? endGameAsset = AssetManager.LoadAsset<GameObject>("EndgamePrefab", "narrator-mod");
        _endGameAudio = AssetManager.LoadAsset<AudioClip>("EndGameAudio", "narrator-mod");
        if (endGameAsset == null || _endGameAudio == null) return;
        
        GameObject endGameObj = Object.Instantiate(endGameAsset, __instance.transform);
        __instance.Navigation.PlayAgainButton.GetComponentInChildren<BoxCollider2D>().enabled = false;
        __instance.Navigation.ExitButton.GetComponentInChildren<BoxCollider2D>().enabled = false;
        __instance.Navigation.ContinueButton.GetComponentInChildren<BoxCollider2D>().enabled = false;

        endGameObj.transform.Find("ButtonBlockage01").position = __instance.Navigation.ExitButton.transform.position + new Vector3(-1.25f, 0.02f, -1f);
        endGameObj.transform.Find("ButtonBlockage02").position = __instance.Navigation.PlayAgainButton.transform.position + new Vector3(1.25f, 0.02f, -1f);

        endGameObj.transform.Find("ButtonBlockage01").localScale = new Vector3(0.05f, 0.05f, 1f);
        endGameObj.transform.Find("ButtonBlockage02").localScale = new Vector3(0.05f, 0.05f, 1f);

        Transform jackler = endGameObj.transform.Find("JacklerAnim");
        Transform player = endGameObj.transform.Find("PlayerAnim");
        Transform realJackler = endGameObj.transform.Find("RealJacklerAnim");

        jackler.position = new Vector3(3f, -0.3f, 0f);
        player.position = new Vector3(-0.3f, -0.5f, 0f);
        realJackler.position = new Vector3(-3.9f, -1f, 0f);   
        realJackler.localScale = new Vector3(0.5f, 0.5f, 0f);

        _jacklerAnim = jackler.GetComponent<SpriteAnim>();
        _playerAnim = player.GetComponent<SpriteAnim>();
        _realJacklerAnim = realJackler.GetComponent<SpriteAnim>();

        __instance.StartCoroutine(StartEndGameScene());
    }

    [HideFromIl2Cpp]
    public static IEnumerator StartEndGameScene()
    {
        SoundManager.Instance.PlaySound(_endGameAudio, false);
        SubtitleManager.Instance.StartSubtitle("roses are red, violets are blue. You know that you love this", "$ir Jackler", _endGameAudio.length);
        yield return new WaitForSeconds(0.7f);
        _realJacklerAnim.Play();
        yield return new WaitForSeconds(0.2f);
        _jacklerAnim.Play();
        SubtitleManager.Instance.StopSubtitle();
    }
}*/