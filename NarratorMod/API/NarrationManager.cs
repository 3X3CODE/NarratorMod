using System.Collections;
using NarratorMod.Components.Subtitles;
using BepInEx.Unity.IL2CPP.Utils;
using NarratorMod.Components.Settings;
using Reactor.Utilities;
using UnityEngine;

namespace NarratorMod.API;

public static class NarrationManager
{
    private static AudioSource? _source;
    public static bool ShouldAddClips = true;
    
    private class QueueItem
    {
        public NarrationEntryNormal? Clip;
        public int Priority;
    }

    private static readonly List<QueueItem> Queue = new();
    public static event Action<NarrationEntryNormal>? OnClipStarted;
    public static event Action<NarrationEntryNormal>? OnClipFinished;

    public static void Enqueue(NarrationEntryNormal clip, int priority = 0)
    {
        if (!ShouldAddClips) return;
        if (clip?.Clip == null)
        {
            Logger<NarratorModPlugin>.Warning($"Tried to queue narration '{clip?.Key}' with no audio clip.");
            return;
        }

        var item = new QueueItem { Clip = clip, Priority = priority };
        
        int insertIndex = Queue.FindIndex(q => q.Priority < priority);
        if (insertIndex == -1)
            Queue.Add(item);
        else
            Queue.Insert(insertIndex, item);

        //Logger<NarratorModPlugin>.Info($"Queued narration '{clip.Key}' (priority {priority})");
    }

    public static void Dequeue(string key)
    {
        int indexToRemove = Queue.RemoveAll(p => p.Clip.Key.Contains(key));
    }

    public static void StopPlayingCurrent()
    {
        if (_source != null) _source.Stop();
    }

    public static IEnumerator CycleQueue()
    {
        while (HudManager.Instance)
        {
            if (Queue.Count > 0)
            {
                var item = Queue[0];
                Queue.RemoveAt(0);

                if (item.Clip?.Clip != null)
                {
                    ShouldAddClips = false;
                    PlayClip(item.Clip);
                    if (SubtitleManager.Instance != null) SubtitleManager.Instance.StartSubtitle(item.Clip.Subtitle, NarratorRegistry.ActiveNarrator.Name, item.Clip.Clip.length);
                    //Logger<NarratorModPlugin>.Info($"{item.Clip.Subtitle}");
                    yield return new WaitForSeconds(item.Clip.Clip.length);
                    yield return AmongUsClient.Instance.StartCoroutine(SubtitleManager.Instance.EndSubtitleCoroutine());
                    OnClipFinished?.Invoke(item.Clip);
                    if (SettingsManager.Instance == null) yield return new WaitForSeconds(5f);
                    ShouldAddClips = true;
                }
            }

            yield return null;
        }
    }

    private static void PlayClip(NarrationEntryNormal clip)
    {
        Logger<NarratorModPlugin>.Info($"Playing narration '{clip.Key}'");
        _source = SoundManager.Instance.PlaySound(clip.Clip, false);
        OnClipStarted?.Invoke(clip);
    }
    
    public static void ClearQueue() => Queue.Clear();

    public static void Dispose()
    {
        ClearQueue();
    }
}