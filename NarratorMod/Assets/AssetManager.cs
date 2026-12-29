using System.Reflection;
using Il2CppInterop.Runtime.InteropTypes.Arrays;
using UnityEngine;

namespace NarratorMod.Assets;

public class AssetManager
{
    public static Dictionary<string, AssetBundle> LoadedBundles = new();

    public static AssetBundle? LoadBundle(string id, Assembly? assembly = null)
    {
        string suffix = OperatingSystem.IsAndroid() ? "android" : "win";
        string name = $"{id}-{suffix}.bundle";
        
        if (LoadedBundles.TryGetValue(id, out var assetBundle))
        {
            if (assetBundle != null) return assetBundle;
        }
        
        assembly ??= Assembly.GetCallingAssembly();
        
        try
        {
            string? resource = assembly.GetManifestResourceNames()
                                   .FirstOrDefault(n => n.Equals(name, StringComparison.OrdinalIgnoreCase))
                               ?? assembly.GetManifestResourceNames()
                                   .FirstOrDefault(n => n.EndsWith("." + name, StringComparison.OrdinalIgnoreCase));

            if (resource == null)
            {
                Error($"No embedded resource '{name}' in {assembly.FullName}");
                return null;
            }

            using Stream stream = assembly.GetManifestResourceStream(resource)!;
            using var ms = new MemoryStream();
            stream.CopyTo(ms);
            byte[] data = ms.ToArray();

            AssetBundle? bundle = AssetBundle.LoadFromMemory((Il2CppStructArray<byte>) data);
            if (bundle == null)
            {
                Error($"The bundle {name} failed to load from {assembly.FullName}");
                return null;
            }

            LoadedBundles[id] = bundle;
            return bundle;
        }
        catch (Exception e)
        {
            Error($"Exception while loading bundle {name}, {e}");
            return null;
        }
    }

    public static T? LoadAsset<T>(string assetName, string bundleId = "") where T : UnityEngine.Object
    {
        if (bundleId == string.Empty)
        {
            foreach (var bundle in LoadedBundles.Values)
                if (bundle != null && bundle.Contains(assetName))
                    return bundle.LoadAsset<T>(assetName);
            return null;
        }

        return LoadedBundles.TryGetValue(bundleId, out var b) && b != null
            ? b.LoadAsset<T>(assetName)
            : null;
    }

    public static Texture2D? GetTexture(string name, string bundleId)
        => LoadAsset<Texture2D>(name, bundleId)?.DontUnload();

    public static void Dispose()
    {
        foreach (var bundle in LoadedBundles.Values)
        {
            if (bundle == null) continue;
            bundle.Unload(true);
        }
        
        LoadedBundles.Clear();
    }
}