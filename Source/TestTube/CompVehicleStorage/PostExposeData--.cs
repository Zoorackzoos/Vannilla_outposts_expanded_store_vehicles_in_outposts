// VehicleStorageMod, Version=0.1.0.0, Culture=neutral, PublicKeyToken=null
// VehicleStorageMod.CompVehicleStorage
using Verse;

public override void PostExposeData()
{
	base.PostExposeData();
	Scribe_Deep.Look(ref storage, "storage", this);
	if (storage == null)
	{
		storage = new ThingOwner<Thing>(this);
	}
}
