// VehicleStorageMod, Version=0.1.0.0, Culture=neutral, PublicKeyToken=null
// VehicleStorageMod.CompVehicleStorage
using System.Collections.Generic;
using System.Linq;
using Vehicles;
using Verse;

public CompVehicleStorage()
{
	storage = new ThingOwner<Thing>(this);
}
