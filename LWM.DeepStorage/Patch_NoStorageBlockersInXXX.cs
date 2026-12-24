using System;
using RimWorld;
using Verse;

namespace LWM.DeepStorage
{
	// Token: 0x02000010 RID: 16
	internal class Patch_NoStorageBlockersInXXX
	{
		// Token: 0x06000048 RID: 72 RVA: 0x00005C00 File Offset: 0x00003E00
		protected static bool Prefix(IntVec3 c, Map map, Thing thing, ref bool __result)
		{
			SlotGroup slotGroup = StoreUtility.GetSlotGroup(c, map);
			CompDeepStorage compDeepStorage;
			if (slotGroup == null || !(((slotGroup != null) ? slotGroup.parent : null) is ThingWithComps) || (compDeepStorage = ThingCompUtility.TryGetComp<CompDeepStorage>(slotGroup.parent as ThingWithComps)) == null)
			{
				return true;
			}
			__result = compDeepStorage.StackableAt(thing, c, map);
			return false;
		}
	}
}
