using UnityEngine;
using Object = UnityEngine.Object;

namespace NarratorMod;

public static class UnityObjectExtensions
{
    public static T DontDestroy<T>(this T obj) where T : Object
    {
        obj.hideFlags |= HideFlags.DontSave;
        return obj;
    }
    
    public static T DontUnload<T>(this T obj) where T : Object
    {
        obj.hideFlags |= HideFlags.DontUnloadUnusedAsset;
        return obj;
    }
    
    public static T DontDestroyOnLoad<T>(this T obj) where T : Object
    {
        Object.DontDestroyOnLoad(obj);
        return obj;
    }
}