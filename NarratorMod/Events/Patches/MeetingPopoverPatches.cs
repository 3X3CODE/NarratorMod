using HarmonyLib;
using NarratorMod.Events.Enums;

namespace NarratorMod.Events.Patches;

[HarmonyPatch]
public class MeetingPopoverPatches
{
    [HarmonyPatch(typeof(EmergencyMinigame), nameof(EmergencyMinigame.Begin))]
    [HarmonyPostfix]
    public static void OpenPatch()
    {
        //Info($"button opened");
        NarrationEvents.RaiseMeetingEvent(MeetingEvents.OpenButton);
    }
}