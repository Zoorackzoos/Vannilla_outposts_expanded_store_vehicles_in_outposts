// VehicleStorageMod, Version=0.1.0.0, Culture=neutral, PublicKeyToken=null
// VehicleStorageMod.CompVehicleStorage
using System.Collections.Generic;
using System.Linq;
using RimWorld.Planet;
using Vehicles;
using Vehicles.World;
using Verse;

public class CompVehicleStorage : WorldObjectComp, IThingHolder
{
	public ThingOwner<Thing> storage;

	public IEnumerable<VehiclePawn> Vehicles => storage.InnerListForReading.OfType<VehiclePawn>();

	public CompVehicleStorage()
	{
		storage = new ThingOwner<Thing>(this);
	}

	public void StoreVehicleFromCaravan(VehicleCaravan caravan, VehiclePawn vehicle)
	{
		if (!caravan.PawnsListForReading.Contains(vehicle))
		{
			return;
		}
		List<Pawn> list = caravan.PawnsListForReading.Where((Pawn oldCaravanPawn) => oldCaravanPawn != vehicle).ToList();
		using (new VehicleCaravan.RecacheDisabler(caravan))
		{
			foreach (Pawn item in list)
			{
				caravan.RemovePawn(item);
				if (!item.IsWorldPawn())
				{
					Find.WorldPawns.PassToWorld(item);
				}
			}
			caravan.RemovePawn(vehicle);
			if (vehicle.IsWorldPawn())
			{
				Find.WorldPawns.RemovePawn(vehicle);
			}
			storage.TryAdd(vehicle);
		}
		if (list.Count > 0)
		{
			VehicleCaravan vehicleCaravan = CaravanHelper.MakeVehicleCaravan(list, caravan.Faction, caravan.Tile, addToWorldPawnsIfNotAlready: true);
			vehicleCaravan.RecacheVehicles();
		}
		caravan.Destroy();
	}

	public void RetrieveVehicleToCaravan(Caravan caravan, VehiclePawn vehicle)
	{
		storage.Remove(vehicle);
		List<Pawn> source = caravan.PawnsListForReading.ToList();
		caravan.RemoveAllPawns();
		List<VehiclePawn> vehicles = source.OfType<VehiclePawn>().ToList();
		vehicles.Add(vehicle);
		List<Pawn> list = source.Where((Pawn pawn) => !(pawn is VehiclePawn)).ToList();
		List<Pawn> list2 = new List<Pawn>(list);
		list2.AddRange(vehicles);
		VehicleCaravan vehicleCaravan = CaravanHelper.MakeVehicleCaravan(list2, caravan.Faction, caravan.Tile, addToWorldPawnsIfNotAlready: true);
		RoleHelper.Distribute(in vehicles, list);
		vehicleCaravan.RecacheVehicles();
		caravan.Destroy();
	}

	public override IEnumerable<FloatMenuOption> GetFloatMenuOptions(Caravan caravan)
	{
		VehicleCaravan vehicleCaravan = caravan as VehicleCaravan;
		if (caravan.Tile != parent.Tile)
		{
			yield break;
		}
		foreach (VehiclePawn vehicle in caravan.PawnsListForReading.OfType<VehiclePawn>())
		{
			yield return new FloatMenuOption("SHWIFTY_Store".Translate(vehicle.LabelShort, parent.Label), delegate
			{
				StoreVehicleFromCaravan(vehicleCaravan, vehicle);
			});
		}
		foreach (VehiclePawn vehicle2 in Vehicles)
		{
			yield return new FloatMenuOption("SHWIFTY_Retrieve".Translate(vehicle2.LabelShort, parent.Label), delegate
			{
				RetrieveVehicleToCaravan(caravan, vehicle2);
			});
		}
	}

	public ThingOwner GetDirectlyHeldThings()
	{
		return storage;
	}

	public void GetChildHolders(List<IThingHolder> outChildren)
	{
		ThingOwnerUtility.AppendThingHoldersFromThings(outChildren, storage);
	}

	public override string CompInspectStringExtra()
	{
		if (Vehicles.Count() > 0)
		{
			return "SHWIFTY_VehiclesInStorage".Translate(Vehicles.Count());
		}
		return null;
	}

	public override void PostExposeData()
	{
		base.PostExposeData();
		Scribe_Deep.Look(ref storage, "storage", this);
		if (storage == null)
		{
			storage = new ThingOwner<Thing>(this);
		}
	}
}
