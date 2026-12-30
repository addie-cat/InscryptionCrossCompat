using BepInEx;
using BepInEx.Logging;
using InscryptionAPI.Card;
using System.Collections;
using System.IO;
using System.Reflection;
using UnityEngine;
using HarmonyLib;

namespace InscryptionCrossCompat
{
    [BepInPlugin(ModIdentifiers.ModGuid, "Inscryption Cross-Compat", "1.0.0")]
    [BepInDependency("cyantist.inscryption.api", BepInDependency.DependencyFlags.HardDependency)]
    public class Plugin : BaseUnityPlugin
    {
        internal static ManualLogSource Log;
        private Harmony harmony;

        private const string HalfSacrificesIconResource = "InscryptionCrossCompat.Resources.half_sacrifices_icon.png";

        private void Awake()
        {
            Log = Logger;

            harmony = new Harmony("addie.inscryption.crosscompat");
            harmony.PatchAll(typeof(Plugin).Assembly);

            Log.LogInfo("Inscryption Cross-Compat loaded!");
        }

        private void Start()
        {
            HalfSacrificesStat.Register(LoadEmbeddedTexture(HalfSacrificesIconResource));

            AllTheSigilsCompat.Install(harmony);

            StartCoroutine(InstallCardListModifierAfterStartup());
            StartCoroutine(ApplyNameOverridesAfterStartup());
        }

        private void OnDestroy()
        {
            harmony?.UnpatchSelf();
        }

        private static Texture2D LoadEmbeddedTexture(string resourceName)
        {
            using (Stream stream =
                Assembly.GetExecutingAssembly().GetManifestResourceStream(resourceName))
            {
                if (stream == null)
                {
                    throw new FileNotFoundException(
                        $"Embedded resource not found: {resourceName}");
                }

                using (var memoryStream = new MemoryStream())
                {
                    stream.CopyTo(memoryStream);

                    var texture = new Texture2D(
                        2, 2, TextureFormat.RGBA32, false);

                    if (!ImageConversion.LoadImage(
                        texture,
                        memoryStream.ToArray(),
                        false))
                    {
                        UnityEngine.Object.Destroy(texture);
                        throw new InvalidDataException(
                            $"Failed to load texture: {resourceName}");
                    }

                    texture.name = "half_sacrifices_icon";
                    return texture;
                }
            }
        }

        private IEnumerator InstallCardListModifierAfterStartup()
        {
            // Allow other plugins to finish their Start methods and register
            // their own card-list modifiers.
            yield return null;

            CompatibilityManager.Initialize();

            CardListModifier.Register();

            Log.LogInfo("Running final card-list sync after API initialization.");

            CardManager.SyncCardList();
        }

        private IEnumerator ApplyNameOverridesAfterStartup()
        {
            yield return null;
            AbilityInventory.ApplyDisplayNameOverrides();
        }
    }
}