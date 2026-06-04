using System;
using HarmonyLib;
using Verse;

namespace VehicleStorageBetterUI
{
    [StaticConstructorOnStartup]
    public static class VehicleStorageBetterUIStartup
    {
        static VehicleStorageBetterUIStartup()
        {
            try
            {
                var harmony = new Harmony("com.vehiclestoragebetterui.patch");
                harmony.PatchAll();
                Log.Message("[VehicleStorageBetterUI] Patches applied successfully.");
            }
            catch (Exception ex)
            {
                Log.Error("[VehicleStorageBetterUI] Exception during Harmony patching: " + ex);
            }
        }
    }

    public class VehicleStorageBetterUIMod : Mod
    {
        public VehicleStorageBetterUIMod(ModContentPack content) : base(content) { }
    }
}
