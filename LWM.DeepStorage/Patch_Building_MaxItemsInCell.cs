using System;
using HarmonyLib;
using Verse;

namespace LWM.DeepStorage
{
	// Token: 0x02000029 RID: 41
	[HarmonyPatch(typeof(Building), "get_MaxItemsInCell")]
	public static class Patch_Building_MaxItemsInCell
	{
		// Token: 0x060000A8 RID: 168 RVA: 0x00009C7C File Offset: 0x00007E7C
		public static bool Prefix(Building __instance, ref int __result)
		{
			CompDeepStorage comp = __instance.GetComp<CompDeepStorage>();
			__result = ((comp != null) ? comp.MaxNumberStacks : __instance.def.building.maxItemsInCell);
			return false;
		}
	}
}
