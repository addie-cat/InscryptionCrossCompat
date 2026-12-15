using System.Collections.Generic;
using DiskCardGame;
using InscryptionAPI.Card;
using UnityEngine;

namespace InscryptionCrossCompat
{
    internal class HalfSacrificesStat : VariableStatBehaviour
    {
        internal static SpecialStatIcon Icon { get; private set; }

        protected override SpecialStatIcon IconType => Icon;

        internal static SpecialTriggeredAbility BehaviourId { get; private set; }

        internal static void Register(Texture2D iconTexture)
        {
            var iconInfo = ScriptableObject.CreateInstance<StatIconInfo>();

            iconInfo.rulebookName = "Half Sacrifices";
            iconInfo.rulebookDescription = "The value represented is equal to half the number of cards sacrificed this turn, rounded up.";

            iconInfo.iconGraphic = iconTexture;
            iconInfo.metaCategories = new List<AbilityMetaCategory>
            {
                AbilityMetaCategory.Part1Rulebook
            };

            iconInfo.appliesToAttack = true;
            iconInfo.appliesToHealth = false;

            var registeredIcon = StatIconManager.Add(
                ModIdentifiers.ModGuid,
                iconInfo,
                typeof(HalfSacrificesStat)
            );

            Icon = registeredIcon.Id;
            BehaviourId = registeredIcon.AbilityId;
        }

        protected override int[] GetStatValues()
        {
            int sacrifices = Singleton<BoardManager>.Instance.SacrificesMadeThisTurn;

            return new int[2]
            {
                (sacrifices + 1) / 2,
                0
            };
        }
    }
}