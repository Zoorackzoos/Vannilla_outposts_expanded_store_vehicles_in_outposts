using System.Collections.Generic;
using System.Linq;
using HarmonyLib;
using Outposts;
using RimWorld.Planet;
using UnityEngine;
using Vehicles;
using VehicleStorageMod;
using Verse;

namespace VehicleStorageBetterUI
{
    // [StaticConstructorOnStartup] makes RimWorld run this class's static constructor on the main
    // thread during startup. Textures may only be loaded on the main thread, so the icons are
    // loaded here (once) instead of lazily.
    [StaticConstructorOnStartup]
    [HarmonyPatch]
    public static class VehicleStorageGizmoPatch
    {
        private static readonly Texture2D StoreIcon =
            ContentFinder<Texture2D>.Get("StoreVehicle", false) ?? BaseContent.BadTex;

        private static readonly Texture2D RetrieveIcon =
            ContentFinder<Texture2D>.Get("RetrieveVehicle", false) ?? BaseContent.BadTex;

        [HarmonyPatch(typeof(Outpost), nameof(Outpost.GetCaravanGizmos))]
        [HarmonyPostfix]
        public static IEnumerable<Gizmo> GetCaravanGizmos_Postfix(
            IEnumerable<Gizmo> __result,
            Outpost __instance,
            Caravan caravan)
        {
            foreach (var gizmo in __result)
                yield return gizmo;

            var storage = __instance.GetComponent<CompVehicleStorage>();
            if (storage == null)
                yield break;

            // ── Store button ─────────────────────────────────────────────────
            bool hasVehiclesInCaravan = caravan.PawnsListForReading
                .OfType<VehiclePawn>().Any();

            var storeCmd = new Command_Action
            {
                defaultLabel = "Store vehicles",
                defaultDesc  = "Move vehicles from this caravan into the outpost for storage.",
                icon         = StoreIcon,
                action       = () => Find.WindowStack.Add(
                    new Dialog_ManageVehicles(
                        __instance, caravan, storage,
                        Dialog_ManageVehicles.Mode.Store))
            };
            if (!hasVehiclesInCaravan)
            {
                storeCmd.Disabled       = true;
                storeCmd.disabledReason = "No vehicles in caravan.";
            }
            yield return storeCmd;

            // ── Retrieve button ──────────────────────────────────────────────
            bool hasStoredVehicles = storage.Vehicles.Any();

            var retrieveCmd = new Command_Action
            {
                defaultLabel = "Retrieve vehicles",
                defaultDesc  = "Move stored vehicles from this outpost back into the caravan.",
                icon         = RetrieveIcon,
                action       = () => Find.WindowStack.Add(
                    new Dialog_ManageVehicles(
                        __instance, caravan, storage,
                        Dialog_ManageVehicles.Mode.Retrieve))
            };
            if (!hasStoredVehicles)
            {
                retrieveCmd.Disabled       = true;
                retrieveCmd.disabledReason = "No vehicles stored in this outpost.";
            }
            yield return retrieveCmd;
        }
    }
}