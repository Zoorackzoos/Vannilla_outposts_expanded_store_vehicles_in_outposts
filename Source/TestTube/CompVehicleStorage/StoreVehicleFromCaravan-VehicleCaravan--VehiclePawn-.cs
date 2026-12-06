// VehicleStorageMod, Version=0.1.0.0, Culture=neutral, PublicKeyToken=null
// VehicleStorageMod.CompVehicleStorage
using System.Collections.Generic;
using System.Linq;
using RimWorld.Planet;
using Vehicles;
using Vehicles.World;
using Verse;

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
