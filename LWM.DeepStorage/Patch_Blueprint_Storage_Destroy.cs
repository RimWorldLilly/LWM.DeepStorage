using System;
using HarmonyLib;
using RimWorld;

namespace LWM.DeepStorage
{
	// Token: 0x02000033 RID: 51
	[HarmonyPatch(typeof(Blueprint_Storage), "Destroy")]
	public static class Patch_Blueprint_Storage_Destroy
	{
		// Token: 0x060000C0 RID: 192 RVA: 0x0000A1F3 File Offset: 0x000083F3
		public static void Prefix(Blueprint_Storage __instance)
		{
			__instance.Map.GetComponent<MapComponentDS>().settingsForBlueprintsAndFrames.Remove(__instance);
		}
	}
}
