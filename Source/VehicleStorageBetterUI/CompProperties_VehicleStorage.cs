using RimWorld;

// NOTE: the namespace and class name are intentionally kept identical to the original
// (commissioned) VehicleStorageMod.dll. The XML patch in Patches/Outpost_tweaks.xml refers to
// "VehicleStorageMod.CompProperties_VehicleStorage", so renaming this would break the patch.
namespace VehicleStorageMod
{
    /// <summary>
    /// Added to the outpost WorldObjectDef by the XML patch. Tells RimWorld to attach a
    /// <see cref="CompVehicleStorage"/> to every outpost.
    /// </summary>
    public class CompProperties_VehicleStorage : WorldObjectCompProperties
    {
        public CompProperties_VehicleStorage()
        {
            compClass = typeof(CompVehicleStorage);
        }
    }
}
