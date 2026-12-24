using System;
using System.Collections.Generic;
using HarmonyLib;
using RimWorld;
using Verse;

namespace LWM.DeepStorage
{
	// Token: 0x02000015 RID: 21
	[HarmonyPatch(typeof(SectionLayer_Things), "Regenerate")]
	public static class PatchDisplay_SectionLayer_Things_Regenerate
	{
		// Token: 0x06000057 RID: 87 RVA: 0x00006228 File Offset: 0x00004428
		private static IEnumerable<CodeInstruction> Transpiler(IEnumerable<CodeInstruction> instructions)
		{
			PatchDisplay_SectionLayer_Things_Regenerate.<Transpiler>d__0 <Transpiler>d__ = new PatchDisplay_SectionLayer_Things_Regenerate.<Transpiler>d__0(-2);
			<Transpiler>d__.<>3__instructions = instructions;
			return <Transpiler>d__;
		}

		// Token: 0x06000058 RID: 88 RVA: 0x00006238 File Offset: 0x00004438
		public static List<Thing> ThingListToDisplay(Map map, IntVec3 loc)
		{
			SlotGroup slotGroup = StoreUtility.GetSlotGroup(loc, map);
			CompDeepStorage compDeepStorage;
			if (slotGroup == null || !(slotGroup.parent is ThingWithComps) || (compDeepStorage = ThingCompUtility.TryGetComp<CompDeepStorage>(slotGroup.parent as ThingWithComps)) == null || compDeepStorage.ShowContents)
			{
				return map.thingGrid.ThingsListAt(loc);
			}
			return map.thingGrid.ThingsListAt(loc).FindAll((Thing t) => !t.def.EverStorable(false));
		}
	}
}
