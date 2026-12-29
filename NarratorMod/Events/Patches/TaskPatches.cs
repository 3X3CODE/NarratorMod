using HarmonyLib;
using NarratorMod.API;
using NarratorMod.Events.Enums;
using UnityEngine;

namespace NarratorMod.Events.Patches;

[HarmonyPatch]
public class TaskPatches
{
    private static float TimeSinceLast;
    private static float TotalElapsed;
    private static float IdleTime;
    public static bool IsDoingTask;
    public static TaskTypes? LastTask;
    
    [HarmonyPatch(typeof(Minigame), nameof(Minigame.Begin))]
    [HarmonyPostfix]
    public static void OnTaskStart(Minigame __instance)
    {
        PlanetSurveillanceMinigame? polusCams = __instance.TryCast<PlanetSurveillanceMinigame>();
        SurveillanceMinigame? skeldAirshipCams = __instance.TryCast<SurveillanceMinigame>();
        FungleSurveillanceMinigame? fungleCams = __instance.TryCast<FungleSurveillanceMinigame>();
        if (Minigame.Instance is EmergencyMinigame or TaskAdderGame || polusCams != null || skeldAirshipCams != null || fungleCams != null)
        {
            IsDoingTask = false;
            return;
        }
        
        IsDoingTask = true;
        TimeSinceLast = 0f;
        TotalElapsed = 0f;
        if (__instance.MyNormTask != null) LastTask = __instance.MyNormTask.TaskType;
    }
    
    [HarmonyPatch(typeof(Minigame), nameof(Minigame.Close), new Type[0])]
    [HarmonyPostfix]
    public static void OnTaskClose(Minigame __instance)
    {
        PlanetSurveillanceMinigame? polusCams = __instance.TryCast<PlanetSurveillanceMinigame>();
        SurveillanceMinigame? skeldAirshipCams = __instance.TryCast<SurveillanceMinigame>();
        FungleSurveillanceMinigame? fungleCams = __instance.TryCast<FungleSurveillanceMinigame>();
        if (Minigame.Instance is EmergencyMinigame or TaskAdderGame  || polusCams != null || skeldAirshipCams != null || fungleCams != null)
        {
            IsDoingTask = false;
            return;
        }
        if (PlayerControl.LocalPlayer.Data.Role.TeamType == RoleTeamTypes.Impostor) return;

        IsDoingTask = false;
        IdleTime = 0f;
        TimeSinceLast = 0f;
        TotalElapsed = 0f;
        LastTask = null;

        if (Minigame.Instance is ProcessDataMinigame downloadMinigame)
        {
            NarrationManager.Dequeue("");
            NarrationManager.StopPlayingCurrent();
        }
    }

    [HarmonyPatch(typeof(PlayerControl), nameof(PlayerControl.CompleteTask))]
    [HarmonyPostfix]
    public static void OnTaskComplete(uint idx)
    {
        NetworkedPlayerInfo.TaskInfo task = PlayerControl.LocalPlayer.Data.FindTaskById(idx);
        if (task.Complete)
        {
            if (IsDoingTask && TotalElapsed < 10f)
            {
                // took too short on task
                //Info($"fast task");
                NarrationEvents.RaiseCrewmateEvent(CrewmateEvents.FastTask);
            }
        }

        LastTask = null;
    }

    [HarmonyPatch(typeof(PlayerControl), nameof(PlayerControl.CompleteTask))]
    [HarmonyPostfix]
    public static void OnAllTasksComplete()
    {
        if (PlayerControl.LocalPlayer.AllTasksCompleted())
        {
            // all tasks completed
            //Info($"all tasks done");
            NarrationEvents.RaiseCrewmateEvent(CrewmateEvents.CompleteAllTasks);
        }
    }

    public static void Deteriorate()
    {
        if (PlayerControl.LocalPlayer.Data.Role.TeamType == RoleTeamTypes.Impostor) return;
        if (MeetingHud.Instance != null) return;
        
        if (IsDoingTask)
        {
            TimeSinceLast += Time.deltaTime;
            TotalElapsed += Time.deltaTime;
            
            if (TimeSinceLast > 20f)
            {
                TimeSinceLast = 0f;
                //Info($"long task");
                NarrationEvents.RaiseCrewmateEvent(CrewmateEvents.LongTask);
            }
        }
        else
        {
            IdleTime += Time.deltaTime;
            
            if (IdleTime > 50f)
            {
                IdleTime = 0f;
                //Info($"no task");
                NarrationEvents.RaiseCrewmateEvent(CrewmateEvents.NoTask);
            }
        }
    }

    [HarmonyPatch(typeof(ProcessDataMinigame), nameof(ProcessDataMinigame.StartStopFill))]
    [HarmonyPostfix]
    public static void ToggleFillPatch()
    {
        
    }
}