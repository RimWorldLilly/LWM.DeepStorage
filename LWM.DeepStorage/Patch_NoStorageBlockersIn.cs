using System;
using HarmonyLib;
using RimWorld;
using Verse;

namespace LWM.DeepStorage
{
	// Token: 0x0200002E RID: 46
	[HarmonyPatch(typeof(StoreUtility), "NoStorageBlockersIn")]
	public static class Patch_NoStorageBlockersIn
	{
		// Token: 0x060000B8 RID: 184 RVA: 0x0000A050 File Offset: 0x00008250
		public static bool Prefix(IntVec3 c, Map map, Thing thing, ref bool __result)
		{
			CompDeepStorage compDeepStorage;
			if (map == null)
			{
				compDeepStorage = null;
			}
			else
			{
				Building building = map.edificeGrid[c];
				compDeepStorage = ((building != null) ? building.GetComp<CompDeepStorage>() : null);
			}
			CompDeepStorage compDeepStorage2 = compDeepStorage;
			if (compDeepStorage2 == null)
			{
				return true;
			}
			__result = compDeepStorage2.StackableAt(thing, c, map);
			return false;
		}
	}
}
