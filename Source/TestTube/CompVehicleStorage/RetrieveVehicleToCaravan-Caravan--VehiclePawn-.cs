// VehicleStorageMod, Version=0.1.0.0, Culture=neutral, PublicKeyToken=null
// VehicleStorageMod.CompVehicleStorage
using System.Collections.Generic;
using System.Linq;
using RimWorld.Planet;
using Vehicles;
using Vehicles.World;
using Verse;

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
