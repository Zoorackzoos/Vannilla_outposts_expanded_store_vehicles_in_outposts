// VehicleStorageMod, Version=0.1.0.0, Culture=neutral, PublicKeyToken=null
// VehicleStorageMod.CompVehicleStorage
using System.Collections.Generic;
using System.Linq;
using RimWorld.Planet;
using Vehicles;
using Vehicles.World;
using Verse;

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
