using System;
using System.Collections.Generic;
using System.Reflection.Emit;
using HarmonyLib;
using Verse;
using Verse.AI;

namespace LWM.DeepStorage
{
	// Token: 0x02000031 RID: 49
	[HarmonyPatch(typeof(HaulAIUtility), "HaulToCellStorageJob")]
	public static class Patch_HaulAIUtility_HaulToCellStorageJob
	{
		// Token: 0x060000BD RID: 189 RVA: 0x0000A153 File Offset: 0x00008353
		public static IEnumerable<CodeInstruction> Transpiler(IEnumerable<CodeInstruction> instructions, ILGenerator generator)
		{
			Patch_HaulAIUtility_HaulToCellStorageJob.<Transpiler>d__0 <Transpiler>d__ = new Patch_HaulAIUtility_HaulToCellStorageJob.<Transpiler>d__0(-2);
			<Transpiler>d__.<>3__instructions = instructions;
			return <Transpiler>d__;
		}

		// Token: 0x060000BE RID: 190 RVA: 0x0000A164 File Offset: 0x00008364
		public static int GetDSSpace(IntVec3 cell, Map map, Thing thing)
		{
			Building building = map.edificeGrid[cell];
			CompDeepStorage compDeepStorage = ((building != null) ? building.GetComp<CompDeepStorage>() : null);
			if (compDeepStorage == null)
			{
				return GridsUtility.GetItemStackSpaceLeftFor(cell, map, thing.def);
			}
			return compDeepStorage.CapacityToStoreThingAt(thing, map, cell);
		}
	}
}
