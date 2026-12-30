using BepInEx.Bootstrap;
using DiskCardGame;
using HarmonyLib;
using System;
using System.Reflection;

namespace InscryptionCrossCompat
{
    // Workaround for ATS softlock when cards with multi-attack sigils die in before finishing their attack
    // Caused by an NPE in their SlotAttackSlot harmony prefix.  This preempts it whenever it would cause the NPE.
    internal static class AllTheSigilsCompat
    {
        private const string PluginGuid = "ATS";
        private const string TargetType = "AllTheSigils.Patches.SlotAttackSlot_patch";
        private const string TargetMethod = "SlotAttackSlotPrefix";

        private static bool installed;

        internal static void Install(Harmony harmony)
        {
            // If ATS is installed
            if (installed || !Chainloader.PluginInfos.ContainsKey(PluginGuid))
            {
                return;
            }

            // And their prefix exists...
            Type patchType = AccessTools.TypeByName(TargetType);
            MethodInfo target = patchType == null ? null : AccessTools.Method(patchType, TargetMethod);

            if (target == null)
            {
                Plugin.Log.LogWarning("Could not locate All The Sigils SlotAttackSlotPrefix. Combat compatibility workaround was not installed.");
                return;
            }

            // Apply an additional prefix that circumvents their prefix when it would cause an NPE
            MethodInfo prefix = AccessTools.Method(typeof(AllTheSigilsCompatibility), nameof(GuardSlotAttackSlotPrefix));

            harmony.Patch(target, prefix: new HarmonyMethod(prefix));
            installed = true;

            Plugin.Log.LogInfo("Installed All The Sigils multi-attack null guard.");
        }

        private static bool GuardSlotAttackSlotPrefix(ref CardSlot attackingSlot, ref CardSlot opposingSlot, ref bool __result)
        {
            if (attackingSlot?.Card != null && opposingSlot?.Card != null)
            {
                return true;
            }

            // Skip All The Sigils' prefix, but allow vanilla combat.
            __result = true;
            return false;
        }
    }
}