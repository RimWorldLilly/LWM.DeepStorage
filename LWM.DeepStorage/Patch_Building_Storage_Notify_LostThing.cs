using System;
using HarmonyLib;
using RimWorld;
using Verse;

namespace LWM.DeepStorage
{
	// Token: 0x0200002B RID: 43
	[HarmonyPatch(typeof(Building_Storage), "Notify_LostThing")]
	public static class Patch_Building_Storage_Notify_LostThing
	{
		// Token: 0x060000AA RID: 170 RVA: 0x00009CC8 File Offset: 0x00007EC8
		private static void Postfix(Thing newItem, Building_Storage __instance)
		{
			MapComponentDS component = __instance.Map.GetComponent<MapComponentDS>();
			foreach (IntVec3 intVec in __instance.AllSlotCells())
			{
				component.DirtyCache(intVec);
			}
		}
	}
}
