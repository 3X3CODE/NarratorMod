using NarratorMod.Assets;
using Reactor.Utilities.Attributes;
using TMPro;
using UnityEngine;

namespace NarratorMod.Credits;

[RegisterInIl2Cpp]
public sealed class CreditsScreenManager : MonoBehaviour
{
    // $ir Jackler(English), Hleb(Polish), Esto Sobrio(Spanish), Nolixo(German)
    private const string NARRATORS = "$ir Jackler(English)";

    public static CreditsScreenManager? Instance;

    public static GameObject Additional;
    private static GameObject _puller;

    public void Awake()
    {
        Instance = this;
        
        TMP_FontAsset font = FindObjectOfType<VersionShower>().text.font;

        foreach (TextMeshPro tmp in GetComponentsInChildren<TextMeshPro>(true))
        {
            tmp.font = font;
        }
        
        Additional = transform.Find("Additional").gameObject;
        TransitionBounceDown transition = Additional.AddComponent<TransitionBounceDown>();
        transition.OutOfFramePos = new Vector3(Additional.transform.position.x, 6f, Additional.transform.position.z);
        transition.InFramePos = new Vector3(Additional.transform.position.x, Additional.transform.position.y,
            Additional.transform.position.z);
    }

    public void OnEnable()
    {
        Transform textParent = transform.Find("Credits");
        if (textParent == null) return;
        
        Transform translatorsTransform = transform.Find("Narrators/Text");
        if (translatorsTransform != null)
        {
            translatorsTransform.GetComponent<TextMeshPro>().text = $"<u><b>Narrators:</b></u> {NARRATORS}";
        }
        
        if (Additional != null) Additional.SetActive(false);
        
        GetPuller().SetActive(false);
        CreditsScreenPuller.Instance.Reset();
    }

    public void OnDisable()
    {
        SetAdditionalInactive();
        GetPuller().SetActive(false);
    }

    private void SetText(Transform parent, string childName, string text)
    {
        Transform child = parent.Find(childName);
        if (child != null)
        {
            var tmp = child.GetComponent<TextMeshPro>();
            if (tmp != null) tmp.text = text;
        }
    }
    
    public static void SetAdditionalInactive()
    {
        if (Additional != null) Additional.SetActive(false);
    }
    
    public GameObject GetPuller()
    {
        if (_puller) return _puller;
        
        _puller = transform.Find("PullerPrefab").gameObject;
        
        CreditsScreenPuller comp = _puller.AddComponent<CreditsScreenPuller>();
        
        comp.OnTargetReached += () =>
        {
            Additional?.SetActive(true);
        };

        _puller.transform.localScale = new Vector3(0.08f, 0.08f, 1f);
        // _puller.transform.localPosition = new Vector3(4f,3f,-5f);
        comp.initialPos = new Vector3(4f,3f,-5f);
        
        DontDestroyOnLoad(_puller);
        _puller.SetActive(false);

        return _puller;
    }

    public void Dispose()
    {
        Destroy(gameObject);
    }
}