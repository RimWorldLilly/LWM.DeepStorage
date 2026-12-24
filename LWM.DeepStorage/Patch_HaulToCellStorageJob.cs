using System;
using System.Collections.Generic;
using System.Reflection.Emit;
using HarmonyLib;
using RimWorld;
using Verse;

namespace LWM.DeepStorage
{
	// Token: 0x0200000D RID: 13
	internal class Patch_HaulToCellStorageJob
	{
		// Token: 0x0600003D RID: 61 RVA: 0x000051BC File Offset: 0x000033BC
		public static IEnumerable<CodeInstruction> Transpiler(IEnumerable<CodeInstruction> instructions, ILGenerator generator)
		{
			Patch_HaulToCellStorageJob.<Transpiler>d__0 <Transpiler>d__ = new Patch_HaulToCellStorageJob.<Transpiler>d__0(-2);
			<Transpiler>d__.<>3__instructions = instructions;
			<Transpiler>d__.<>3__generator = generator;
			return <Transpiler>d__;
		}

		// Token: 0x0600003E RID: 62 RVA: 0x000051D4 File Offset: 0x000033D4
		public static Thing NullOrLastThingAt(Map map, IntVec3 c, ThingDef def)
		{
			CompDeepStorage comp = (StoreUtility.GetSlotGroup(c, map).parent as ThingWithComps).GetComp<CompDeepStorage>();
			List<Thing> list = map.thingGrid.ThingsListAtFast(c);
			int num = comp.MaxNumberStacks;
			Thing thing = null;
			for (int i = 0; i < list.Count; i++)
			{
				if (list[i].def.EverStorable(false))
				{
					num--;
					if (list[i].def == def)
					{
						if (thing == null)
						{
							thing = list[i];
						}
						else if (list[i].stackCount <= thing.stackCount)
						{
							thing = list[i];
						}
					}
				}
			}
			if (num > 0)
			{
				return null;
			}
			return thing;
		}
	}
}
