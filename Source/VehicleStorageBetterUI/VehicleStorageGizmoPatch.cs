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
    [HarmonyPatch]
    public static class VehicleStorageGizmoPatch
    {
        private static Texture2D _storeIcon;
        private static Texture2D _retrieveIcon;

        private static Texture2D StoreIcon
        {
            get
            {
                if (_storeIcon == null)
                    _storeIcon = ContentFinder<Texture2D>.Get("UI/StoreVehicle", false) ?? BaseContent.BadTex;
                return _storeIcon;
            }
        }

        private static Texture2D RetrieveIcon
        {
            get
            {
                if (_retrieveIcon == null)
                    _retrieveIcon = ContentFinder<Texture2D>.Get("UI/RetrieveVehicle", false) ?? BaseContent.BadTex;
                return _retrieveIcon;
            }
        }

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