// VehicleStorageMod, Version=0.1.0.0, Culture=neutral, PublicKeyToken=null
// VehicleStorageMod.CompVehicleStorage
using System.Collections.Generic;
using Verse;

public void GetChildHolders(List<IThingHolder> outChildren)
{
	ThingOwnerUtility.AppendThingHoldersFromThings(outChildren, storage);
}
