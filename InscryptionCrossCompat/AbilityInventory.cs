using DiskCardGame;
using InscryptionAPI.Card;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;

namespace InscryptionCrossCompat
{
    internal static class AbilityInventory
    {
        private sealed class AbilityUsage
        {
            public string CardSource;
            public string AbilityOwner;
            public string CardName;
            public Ability AbilityId;
        }

        private static readonly FieldInfo RulebookDescriptionField = typeof(AbilityInfo).GetField("rulebookDescription", BindingFlags.Instance | BindingFlags.NonPublic);

        internal static void LogSummary()
        {
            var cards = CardManager.AllCardsCopy.ToList();
            var abilities = AbilityManager.AllAbilities.ToList();

            int baseGameCount = abilities.Count(
                a => string.IsNullOrEmpty(a.ModGUID));

            Plugin.Log.LogInfo(
                $"Total registered abilities: {abilities.Count} " +
                $"({baseGameCount} base game)");

            var groups = abilities
                .Where(a => !string.IsNullOrEmpty(a.ModGUID))
                .GroupBy(a => a.ModGUID)
                .OrderBy(g => g.Key);

            foreach (var group in groups)
            {
                Plugin.Log.LogInfo(
                    $"Ability group: modGUID='{group.Key}', " +
                    $"count={group.Count()}");

                foreach (var ability in group.OrderBy(
                    a => a.Info.rulebookName))
                {
                    string name = ability.Info.rulebookName;
                    string infoName = ability.Info.name;

                    string behavior =
                        ability.AbilityBehavior?.FullName ?? "<none>";

                    int cardCount = cards.Count(card =>
                        card != null &&
                        card.Abilities.Contains(ability.Id));

                    Plugin.Log.LogInfo(
                        $"Ability: name='{name}', " +
                        $"infoName='{infoName}', " +
                        $"id='{ability.Id}', " +
                        $"cards={cardCount}, " +
                        $"behavior='{behavior}'");
                }
            }
        }

        private static string GetRulebookDescription(AbilityInfo info)
        {
            return RulebookDescriptionField?.GetValue(info) as string
                ?? "<unavailable>";
        }



        internal static void LogUsageMatrix()
        {
            var cards = CardManager.AllCardsCopy
                .Where(c => c != null)
                .ToList();


            // Log Duplicates
            var duplicateAbilityIds = AbilityManager.AllAbilities
                .Where(a => a != null)
                .GroupBy(a => a.Id)
                .Where(g => g.Select(a =>
                    string.IsNullOrEmpty(a.ModGUID) ? "<base game>" : a.ModGUID
                ).Distinct().Count() > 1);

            foreach (var group in duplicateAbilityIds)
            {
                string owners = string.Join(", ", group
                    .Select(a => string.IsNullOrEmpty(a.ModGUID) ? "<base game>" : a.ModGUID)
                    .Distinct());

                Plugin.Log.LogWarning(
                    $"Ability ID registered by multiple owners: id='{group.Key}', owners=[{owners}]");
            }

            // Use the first registration for each ID.
            var abilitiesById = AbilityManager.AllAbilities
                .Where(a => a != null)
                .GroupBy(a => a.Id)
                .ToDictionary(g => g.Key, g => g.First());

            var usages = new List<AbilityUsage>();

            foreach (var card in cards)
            {
                bool targetCard = IsTargetCard(card);
                string cardSource = GetCardSource(card);

                foreach (var abilityId in card.Abilities.Distinct())
                {

                    if (!abilitiesById.TryGetValue(abilityId, out var ability))
                        continue;

                    string owner = string.IsNullOrEmpty(ability.ModGUID)
                        ? "<base game>"
                        : ability.ModGUID;

                    // Include target cards using any abilities,
                    // and any cards using abilities from target mods.
                    if (!targetCard && !IsTargetAbilityOwner(owner))
                        continue;

                    usages.Add(new AbilityUsage
                    {
                        CardSource = cardSource,
                        AbilityOwner = owner,
                        CardName = card.name,
                        AbilityId = abilityId
                    });
                }
            }

            var groups = usages
                .GroupBy(u => new
                {
                    u.CardSource,
                    u.AbilityOwner
                })
                .OrderBy(g => g.Key.CardSource)
                .ThenBy(g => g.Key.AbilityOwner);

            foreach (var group in groups)
            {
                int cardCount = group
                    .Select(u => u.CardName)
                    .Distinct()
                    .Count();

                int abilityCount = group
                    .Select(u => u.AbilityId)
                    .Distinct()
                    .Count();

                Plugin.Log.LogInfo(
                    $"Ability usage: cards='{group.Key.CardSource}', " +
                    $"abilityOwner='{group.Key.AbilityOwner}', " +
                    $"cards={cardCount}, abilities={abilityCount}, " +
                    $"links={group.Count()}");
            }

            foreach (var card in cards.Where(c => GetCardSource(c) == ModIdentifiers.LftdPrefix))
            {
                foreach (var abilityId in card.Abilities.Distinct())
                {
                    if (!abilitiesById.TryGetValue(abilityId, out var ability))
                        continue;

                    string owner = string.IsNullOrEmpty(ability.ModGUID)
                        ? "<base game>"
                        : ability.ModGUID;

                    if (owner == "<base game>" || owner == ModIdentifiers.LftdPrefix)
                        continue;

                    string abilityName = ability.Info?.rulebookName;

                    if (string.IsNullOrWhiteSpace(abilityName))
                        abilityName = "<unnamed>";

                    Plugin.Log.LogInfo(
                        $"LFTD external ability: card='{card.name}', " +
                        $"owner='{owner}', ability='{abilityName}' (id={abilityId})");
                }
            }

            var duplicateNames = new HashSet<string>
            {
                "Giant",
                "Electric",
                "Resistant",
                "Burning",
                "Short",
                "Tribe Health"
            };

            var duplicates = AbilityManager.AllAbilities
                .Where(a => a?.Info != null)
                .Where(a => duplicateNames.Contains(a.Info.rulebookName))
                .GroupBy(a => a.Info.rulebookName);

            foreach (var group in duplicates)
            {
                foreach (var ability in group.OrderBy(a => a.ModGUID))
                {
                    string description = GetRulebookDescription(ability.Info);

                    Plugin.Log.LogInfo(
                        $"Ability details: name='{ability.Info.rulebookName}', " +
                        $"owner='{ability.ModGUID}', " +
                        $"id='{ability.Id}', " +
                        $"behavior='{ability.AbilityBehavior}', " +
                        $"description='{description}'");
                }
            }

            foreach (var ability in AbilityManager.AllAbilities
                .Where(a => a != null &&
                    a.Info != null &&
                    (a.Info.rulebookName == "Giant" ||
                    a.Info.rulebookName == "Burning")))
                {
                    Plugin.Log.LogInfo(
                        $"Ability implementation: name='{ability.Info.rulebookName}', " +
                        $"owner='{ability.ModGUID}', " +
                        $"id='{ability.Id}', " +
                        $"behavior='{ability.AbilityBehavior}'");
                }
        }

        private static bool IsTargetCard(CardInfo card)
        {
            string tag = card.GetModTag();
            string prefix = card.GetModPrefix();

            return tag == ModIdentifiers.BestiaryGuid
                || tag == ModIdentifiers.SigilariumGuid
                || (tag == ModIdentifiers.JsonLoaderGuid
                    && (prefix == ModIdentifiers.LftdPrefix || prefix == ModIdentifiers.SomeFelinesPrefix));
        }

        private static bool IsTargetAbilityOwner(string owner)
        {
            return owner == ModIdentifiers.SigilariumGuid
                || owner == ModIdentifiers.LftdPrefix
                || owner.StartsWith(
                    ModIdentifiers.SomeFelinesPrefix + ".sigil.",
                    StringComparison.Ordinal);
        }

        private static string GetCardSource(CardInfo card)
        {
            string tag = card.GetModTag();
            string prefix = card.GetModPrefix();

            if (tag == ModIdentifiers.BestiaryGuid)
                return "Bestiary";

            if (tag == ModIdentifiers.SigilariumGuid)
                return "Sigilarium";

            if (tag == ModIdentifiers.JsonLoaderGuid)
            {
                if (prefix == ModIdentifiers.LftdPrefix)
                    return ModIdentifiers.LftdPrefix;

                if (prefix == ModIdentifiers.SomeFelinesPrefix)
                    return "Some Felines";

                return $"JSONLoader/{prefix ?? "<none>"}";
            }

            return string.IsNullOrEmpty(tag) ? "<untagged>" : tag;
        }

        internal static void ApplyDisplayNameOverrides()
        {
            if (!ModDetector.IsLoaded(ModIdentifiers.ExtraVoidGuid))
            {
                return;
            }

            RenameAbility(
                ModIdentifiers.ExtraVoidGuid,
                "Giant",
                "Lunker");

            RenameAbility(
                ModIdentifiers.ExtraVoidGuid,
                "Burning",
                "Burning Spirit");
        }

        private static void RenameAbility(string owner, string originalName, string newName)
        {
            var matches = AbilityManager.AllAbilities
                .Where(a => a != null &&
                            a.ModGUID == owner &&
                            a.Info != null &&
                            a.Info.rulebookName == originalName)
                .ToList();

            if (matches.Count != 1)
            {
                Plugin.Log.LogWarning(
                    $"Could not uniquely identify ability for rename: " +
                    $"owner='{owner}', name='{originalName}', matches={matches.Count}");
                return;
            }

            matches[0].Info.rulebookName = newName;

            Plugin.Log.LogInfo(
                $"Renamed ability: owner='{owner}', " +
                $"'{originalName}' -> '{newName}', id='{matches[0].Id}'");
        }
    }
}