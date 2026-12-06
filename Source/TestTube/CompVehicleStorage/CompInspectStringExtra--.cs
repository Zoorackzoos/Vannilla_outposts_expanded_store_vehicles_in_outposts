// VehicleStorageMod, Version=0.1.0.0, Culture=neutral, PublicKeyToken=null
// VehicleStorageMod.CompVehicleStorage
using System.Linq;
using Verse;

public override string CompInspectStringExtra()
{
	if (Vehicles.Count() > 0)
	{
		return "SHWIFTY_VehiclesInStorage".Translate(Vehicles.Count());
	}
	return null;
}
