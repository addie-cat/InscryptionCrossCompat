using BepInEx.Bootstrap;
using DiskCardGame;
using HarmonyLib;
using InscryptionAPI.Card;
using InscryptionAPI.Guid;

[HarmonyPatch(typeof(CardInfo), nameof(CardInfo.Sacrificable), MethodType.Getter)]
internal static class NobleSacrificeTerrainPatch
{
    private static bool resolved;
    private static bool installed;
    private static Ability nobleSacrifice;

    [HarmonyPostfix]
    [HarmonyPriority(Priority.Last)]
    private static void Postfix(CardInfo __instance, ref bool __result)
    {
        if (__result || __instance == null || !__instance.HasTrait(Trait.Terrain))
        {
            return;
        }

        PlayableCard card = __instance.GetPlayableCard();
        if (card == null)
        {
            return;
        }

        if (!resolved)
        {
            resolved = true;
            installed = Chainloader.PluginInfos.ContainsKey("ATS");

            if (installed)
            {
                nobleSacrifice = GuidManager.GetEnumValue<Ability>("org.memez4life.inscryption.customsigils", "Noble Sacrifice");
            }
        }

        if (installed && card.HasAbility(nobleSacrifice))
        {
            __result = true;
        }
    }
}