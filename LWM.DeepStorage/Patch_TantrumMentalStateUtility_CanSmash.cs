using System;
using HarmonyLib;
using RimWorld;
using Verse;
using Verse.AI;

namespace LWM.DeepStorage
{
	// Token: 0x02000002 RID: 2
	[HarmonyPatch(typeof(TantrumMentalStateUtility), "CanSmash")]
	internal static class Patch_TantrumMentalStateUtility_CanSmash
	{
		// Token: 0x06000001 RID: 1 RVA: 0x00002050 File Offset: 0x00000250
		[HarmonyPostfix]
		private static void AfterCanSmash(Pawn pawn, Thing thing, ref bool __result)
		{
			if (__result && ThingCompUtility.TryGetComp<CompDeepStorage>(thing) == null)
			{
				SlotGroup slotGroup = StoreUtility.GetSlotGroup(thing.Position, pawn.Map);
				ThingWithComps thingWithComps = ((slotGroup != null) ? slotGroup.parent : null) as ThingWithComps;
				if (thingWithComps != null)
				{
					CompDeepStorage comp = thingWithComps.GetComp<CompDeepStorage>();
					if (comp != null)
					{
						if (!Utils.TopThingInDeepStorage.Contains(thing) || thing.thingIDNumber % 2 == 1)
						{
							__result = false;
							return;
						}
						if (comp.CdsProps.isSecure && thing.thingIDNumber % 10 != 0)
						{
							__result = false;
							return;
						}
					}
				}
			}
		}
	}
}
