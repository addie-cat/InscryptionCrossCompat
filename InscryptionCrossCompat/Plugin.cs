using BepInEx;
using BepInEx.Logging;
using System.Collections;

namespace InscryptionCrossCompat
{
    [BepInPlugin(
        "addie.inscryption.crosscompat",
        "Inscryption Cross-Compat",
        "1.0.0")]
    public class Plugin : BaseUnityPlugin
    {
        internal static ManualLogSource Log;

        private void Awake()
        {
            Log = Logger;
            TribeInventory.RegisterCardListModifier();

            Log.LogInfo("Inscryption Cross-Compat loaded!");
        }

        private void Start()
        {
            CompatibilityManager.Initialize();
            StartCoroutine(ApplyNameOverridesAfterStartup());
        }

        private IEnumerator ApplyNameOverridesAfterStartup()
        {
            yield return null;
            AbilityInventory.ApplyDisplayNameOverrides();
        }
    }
}