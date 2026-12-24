using System;
using System.Collections.Generic;
using HarmonyLib;
using RimWorld;
using Verse;

namespace LWM.DeepStorage
{
	// Token: 0x02000018 RID: 24
	[HarmonyPatch(typeof(Thing), "DeSpawn")]
	internal static class Cleanup_For_DeepStorage_Thing_At_DeSpawn
	{
		// Token: 0x0600005B RID: 91 RVA: 0x00006520 File Offset: 0x00004720
		private static void Prefix(Thing __instance)
		{
			if (!Utils.TopThingInDeepStorage.Remove(__instance))
			{
				return;
			}
			if (__instance.Position == IntVec3.Invalid)
			{
				return;
			}
			SlotGroup slotGroup = StoreUtility.GetSlotGroup(__instance.Position, __instance.Map);
			ThingWithComps thingWithComps = ((slotGroup != null) ? slotGroup.parent : null) as ThingWithComps;
			CompDeepStorage compDeepStorage;
			if ((compDeepStorage = ((thingWithComps != null) ? ThingCompUtility.TryGetComp<CompDeepStorage>(thingWithComps) : null)) == null)
			{
				return;
			}
			if (!compDeepStorage.ShowContents)
			{
				return;
			}
			List<Thing> list = __instance.Map.thingGrid.ThingsListAtFast(__instance.Position);
			for (int i = list.Count - 1; i >= 0; i--)
			{
				if (list[i].def.EverStorable(false) && list[i] != __instance)
				{
					Utils.TopThingInDeepStorage.Add(list[i]);
					return;
				}
			}
		}
	}
}
