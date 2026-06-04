using System.Collections.Generic;
using System.Linq;
using HarmonyLib;
using Outposts;
using RimWorld.Planet;
using Vehicles;
using VehicleStorageMod;
using Verse;

namespace VehicleStorageBetterUI
{
    [HarmonyPatch]
    public static class VehicleStorageGizmoPatch
    {
        /// <summary>
        /// Adds Store and Retrieve vehicle buttons to the outpost's caravan gizmos,
        /// but only when the outpost has a CompVehicleStorage component.
        /// Store button: visible when caravan has at least one VehiclePawn.
        /// Retrieve button: visible when storage has at least one vehicle stored.
        /// </summary>
        [HarmonyPatch(typeof(Outpost), nameof(Outpost.GetCaravanGizmos))]
        [HarmonyPostfix]
        public static IEnumerable<Gizmo> GetCaravanGizmos_Postfix(
            IEnumerable<Gizmo> __result,
            Outpost __instance,
            Caravan caravan)
        {
            // Pass through all existing gizmos untouched
            foreach (var gizmo in __result)
                yield return gizmo;

            // Only add our buttons if this outpost has vehicle storage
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
                icon         = Verse.TexButton.Drop,
                action       = () => Find.WindowStack.Add(
                    new Dialog_ManageVehicles(
                        __instance, caravan, storage,
                        Dialog_ManageVehicles.Mode.Store))
            };
            if (!hasVehiclesInCaravan)
            {
                storeCmd.Disabled      = true;
                storeCmd.disabledReason = "No vehicles in caravan.";
            }
            yield return storeCmd;

            // ── Retrieve button ──────────────────────────────────────────────
            bool hasStoredVehicles = storage.Vehicles.Any();

            var retrieveCmd = new Command_Action
            {
                defaultLabel = "Retrieve vehicles",
                defaultDesc  = "Move stored vehicles from this outpost back into the caravan.",
                icon         = Verse.TexButton.SelectOverlappingNext,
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
