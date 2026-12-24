using System;
using System.Collections.Generic;
using HarmonyLib;
using RimWorld;
using Verse;

namespace LWM.DeepStorage
{
	// Token: 0x02000016 RID: 22
	[HarmonyPatch(typeof(Building_Storage), "SpawnSetup")]
	public static class PatchDisplay_SpawnSetup
	{
		// Token: 0x06000059 RID: 89 RVA: 0x000062B8 File Offset: 0x000044B8
		public static void Postfix(Building_Storage __instance, Map map, bool respawningAfterLoad)
		{
			CompDeepStorage comp;
			if ((comp = __instance.GetComp<CompDeepStorage>()) == null)
			{
				return;
			}
			foreach (IntVec3 intVec in __instance.AllSlotCells())
			{
				if (!respawningAfterLoad)
				{
					map.GetComponent<MapComponentDS>().DirtyCache(intVec);
				}
				List<Thing> list = map.thingGrid.ThingsListAt(intVec);
				bool flag = false;
				for (int i = list.Count - 1; i >= 0; i--)
				{
					Thing thing = list[i];
					if (thing.Spawned && thing.def.EverStorable(false))
					{
						if (comp.CdsProps.overlayType != GuiOverlayType.Normal || !comp.ShowContents)
						{
							map.listerThings.ThingsInGroup(38).Remove(thing);
						}
						if (thing.def.drawerType != 2)
						{
							if (!flag)
							{
								Utils.TopThingInDeepStorage.Add(thing);
							}
							if (!comp.ShowContents)
							{
								map.dynamicDrawManager.DeRegisterDrawable(thing);
							}
						}
						flag = true;
						if (!comp.ShowContents)
						{
							map.tooltipGiverList.Notify_ThingDespawned(thing);
						}
					}
				}
				list.Remove(__instance);
				list.Add(__instance);
			}
		}
	}
}
