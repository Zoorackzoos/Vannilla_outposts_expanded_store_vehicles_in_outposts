using System.Collections.Generic;
using System.Linq;
using RimWorld.Planet;
using Vehicles;
using Vehicles.World;
using Verse;

// NOTE: namespace and class name are kept identical to the original VehicleStorageMod.dll so the
// XML patch (Patches/Outpost_tweaks.xml) keeps resolving. Field names ("storage" and its
// Scribe label) are kept too, so existing savegames load unchanged.
namespace VehicleStorageMod
{
    /// <summary>
    /// World object comp, attached to outposts, that holds vehicles in a ThingOwner.
    /// Provides:
    ///  - the right-click (float menu) "Store / Retrieve" options when a caravan is on the
    ///    outpost's tile,
    ///  - the store/retrieve operations used by those options and by Dialog_ManageVehicles,
    ///  - saving/loading of the stored vehicles.
    /// </summary>
    public class CompVehicleStorage : WorldObjectComp, IThingHolder
    {
        /// <summary>The stored vehicles. Public because Dialog_ManageVehicles falls back to it.</summary>
        public ThingOwner<Thing> storage;

        public CompVehicleStorage()
        {
            storage = new ThingOwner<Thing>(this);
        }

        /// <summary>All vehicles currently stored in this outpost.</summary>
        public IEnumerable<VehiclePawn> Vehicles => storage.InnerListForReading.OfType<VehiclePawn>();

        // ── store ────────────────────────────────────────────────────────────────

        /// <summary>Stores one vehicle. Prefer <see cref="StoreVehiclesFromCaravan"/> for several.</summary>
        public void StoreVehicleFromCaravan(VehicleCaravan caravan, VehiclePawn vehicle)
        {
            StoreVehiclesFromCaravan(caravan, new[] { vehicle });
        }

        /// <summary>
        /// Moves the given vehicles from the caravan into storage in ONE operation.
        /// Everyone/everything else in the caravan is rebuilt into a fresh caravan on the same tile.
        /// (The original code did this once per vehicle, which destroyed the caravan after the
        /// first vehicle and silently skipped the rest when several were selected.)
        /// </summary>
        public void StoreVehiclesFromCaravan(VehicleCaravan caravan, IEnumerable<VehiclePawn> toStore)
        {
            if (caravan == null || toStore == null)
                return;

            List<Pawn> caravanPawns = caravan.PawnsListForReading;
            List<VehiclePawn> vehicles = toStore
                .Where(v => v != null && caravanPawns.Contains(v))
                .Distinct()
                .ToList();
            if (vehicles.Count == 0)
                return;

            List<Pawn> remaining = caravanPawns.Where(p => !vehicles.Contains(p)).ToList();

            using (new VehicleCaravan.RecacheDisabler(caravan))
            {
                foreach (Pawn pawn in remaining)
                {
                    caravan.RemovePawn(pawn);
                    if (!pawn.IsWorldPawn())
                        Find.WorldPawns.PassToWorld(pawn);
                }

                foreach (VehiclePawn vehicle in vehicles)
                {
                    caravan.RemovePawn(vehicle);
                    if (vehicle.IsWorldPawn())
                        Find.WorldPawns.RemovePawn(vehicle);
                    storage.TryAdd(vehicle);
                }
            }

            if (remaining.Count > 0)
            {
                VehicleCaravan newCaravan = CaravanHelper.MakeVehicleCaravan(
                    remaining, caravan.Faction, caravan.Tile, addToWorldPawnsIfNotAlready: true);
                newCaravan.RecacheVehicles();
            }

            caravan.Destroy();
        }

        // ── retrieve ─────────────────────────────────────────────────────────────

        /// <summary>Retrieves one vehicle. Prefer <see cref="RetrieveVehiclesToCaravan"/> for several.</summary>
        public void RetrieveVehicleToCaravan(Caravan caravan, VehiclePawn vehicle)
        {
            RetrieveVehiclesToCaravan(caravan, new[] { vehicle });
        }

        /// <summary>
        /// Moves the given stored vehicles into the caravan in ONE operation. The caravan is
        /// rebuilt as a VehicleCaravan containing its old pawns plus the retrieved vehicles.
        /// </summary>
        public void RetrieveVehiclesToCaravan(Caravan caravan, IEnumerable<VehiclePawn> toRetrieve)
        {
            if (caravan == null || toRetrieve == null)
                return;

            List<VehiclePawn> retrieved = toRetrieve
                .Where(v => v != null && storage.Contains(v))
                .Distinct()
                .ToList();
            if (retrieved.Count == 0)
                return;

            foreach (VehiclePawn vehicle in retrieved)
                storage.Remove(vehicle);

            List<Pawn> oldPawns = caravan.PawnsListForReading.ToList();
            caravan.RemoveAllPawns();

            List<VehiclePawn> vehicles = oldPawns.OfType<VehiclePawn>().ToList();
            vehicles.AddRange(retrieved);
            List<Pawn> nonVehiclePawns = oldPawns.Where(p => !(p is VehiclePawn)).ToList();

            List<Pawn> allPawns = new List<Pawn>(nonVehiclePawns);
            allPawns.AddRange(vehicles);

            VehicleCaravan newCaravan = CaravanHelper.MakeVehicleCaravan(
                allPawns, caravan.Faction, caravan.Tile, addToWorldPawnsIfNotAlready: true);
            RoleHelper.Distribute(in vehicles, nonVehiclePawns);
            newCaravan.RecacheVehicles();

            caravan.Destroy();
        }

        // ── world map right-click menu ───────────────────────────────────────────

        /// <summary>
        /// The options shown when right-clicking the outpost on the world map with a caravan
        /// selected (only while the caravan is on the outpost's tile).
        /// </summary>
        public override IEnumerable<FloatMenuOption> GetFloatMenuOptions(Caravan caravan)
        {
            if (caravan.Tile != parent.Tile)
                yield break;

            VehicleCaravan vehicleCaravan = caravan as VehicleCaravan;

            // Store options only make sense for a vehicle caravan.
            if (vehicleCaravan != null)
            {
                foreach (VehiclePawn vehicle in caravan.PawnsListForReading.OfType<VehiclePawn>().ToList())
                {
                    VehiclePawn captured = vehicle;
                    yield return new FloatMenuOption(
                        "SHWIFTY_Store".Translate(captured.LabelShort, parent.Label),
                        () => StoreVehicleFromCaravan(vehicleCaravan, captured));
                }
            }

            foreach (VehiclePawn vehicle in Vehicles.ToList())
            {
                VehiclePawn captured = vehicle;
                yield return new FloatMenuOption(
                    "SHWIFTY_Retrieve".Translate(captured.LabelShort, parent.Label),
                    () => RetrieveVehicleToCaravan(caravan, captured));
            }
        }

        // ── inspect pane ─────────────────────────────────────────────────────────

        public override string CompInspectStringExtra()
        {
            int count = Vehicles.Count();
            if (count > 0)
                return "SHWIFTY_VehiclesInStorage".Translate(count);
            return null;
        }

        // ── IThingHolder ─────────────────────────────────────────────────────────

        public ThingOwner GetDirectlyHeldThings()
        {
            return storage;
        }

        public void GetChildHolders(List<IThingHolder> outChildren)
        {
            ThingOwnerUtility.AppendThingHoldersFromThings(outChildren, GetDirectlyHeldThings());
        }

        // ── saving ───────────────────────────────────────────────────────────────

        public override void PostExposeData()
        {
            base.PostExposeData();
            // Keep the "storage" label: it is what existing savegames contain.
            Scribe_Deep.Look(ref storage, "storage", this);
            if (storage == null)
                storage = new ThingOwner<Thing>(this);
        }
    }
}
