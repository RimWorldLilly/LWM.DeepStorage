using System;
using System.Collections.Generic;
using HarmonyLib;
using RimWorld;
using Verse;

namespace LWM.DeepStorage
{
	// Token: 0x02000019 RID: 25
	[HarmonyPatch(typeof(Building), "DeSpawn")]
	public static class Patch_Building_DeSpawn_For_Building_Storage
	{
		// Token: 0x0600005C RID: 92 RVA: 0x000065E8 File Offset: 0x000047E8
		[HarmonyPriority(800)]
		public static void Prefix(Building __instance)
		{
			if (__instance.GetComp<CompDeepStorage>() == null)
			{
				return;
			}
			Map map = __instance.Map;
			if (map == null)
			{
				Log.Error("DeepStorage despawning: Map is null; some assets may not display properly: " + __instance.ToString());
				return;
			}
			ISlotGroupParent slotGroupParent = __instance as Building_Storage;
			if (slotGroupParent == null)
			{
				Log.Warning("LWM.DeepStorage: despawning comp owner that is not Building_Storage: " + __instance.Label + "\nDisplay of items may be incorrect!");
				return;
			}
			foreach (IntVec3 intVec in slotGroupParent.AllSlotCells())
			{
				__instance.Map.GetComponent<MapComponentDS>().DirtyCache(intVec);
				List<Thing> list = map.thingGrid.ThingsListAt(intVec);
				for (int i = 0; i < list.Count; i++)
				{
					Thing thing = list[i];
					Utils.TopThingInDeepStorage.Remove(thing);
					if (thing == null)
					{
						Log.Warning("DeepStorage despawning: tried to clean up null object");
					}
					else if (thing.Spawned && thing.def.EverStorable(false))
					{
						if (thing.def.drawerType != 2)
						{
							map.dynamicDrawManager.RegisterDrawable(thing);
						}
						if (ThingListGroupHelper.Includes(38, thing.def) && !map.listerThings.ThingsInGroup(38).Contains(thing))
						{
							map.listerThings.ThingsInGroup(38).Add(thing);
						}
						map.tooltipGiverList.Notify_ThingDespawned(thing);
						map.tooltipGiverList.Notify_ThingSpawned(thing);
					}
				}
			}
		}
	}
}
