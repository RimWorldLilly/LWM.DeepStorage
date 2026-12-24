using System;
using System.Collections.Generic;
using HarmonyLib;
using RimWorld;
using Verse;

namespace LWM.DeepStorage
{
	// Token: 0x02000017 RID: 23
	[HarmonyPatch(typeof(Building_Storage), "Notify_ReceivedThing")]
	public static class PatchDisplay_Notify_ReceivedThing
	{
		// Token: 0x0600005A RID: 90 RVA: 0x00006404 File Offset: 0x00004604
		public static void Postfix(Building_Storage __instance, Thing newItem)
		{
			CompDeepStorage compDeepStorage;
			if ((compDeepStorage = ((__instance != null) ? ThingCompUtility.TryGetComp<CompDeepStorage>(__instance) : null)) == null)
			{
				return;
			}
			if (!newItem.Spawned)
			{
				return;
			}
			List<Thing> list = newItem.Map.thingGrid.ThingsListAt(newItem.Position);
			list.Remove(__instance);
			list.Add(__instance);
			foreach (Thing thing in list)
			{
				Utils.TopThingInDeepStorage.Remove(thing);
			}
			if (newItem.def.drawerType != 2)
			{
				if (compDeepStorage.ShowContents)
				{
					Utils.TopThingInDeepStorage.Add(newItem);
				}
				else
				{
					__instance.Map.dynamicDrawManager.DeRegisterDrawable(newItem);
				}
			}
			if (compDeepStorage.CdsProps.overlayType != GuiOverlayType.Normal || !compDeepStorage.ShowContents)
			{
				__instance.Map.listerThings.ThingsInGroup(38).Remove(newItem);
			}
			if (!compDeepStorage.ShowContents)
			{
				return;
			}
			__instance.Map.tooltipGiverList.Notify_ThingDespawned(newItem);
			newItem.DirtyMapMesh(newItem.Map);
		}
	}
}
