using System;
using System.Collections.Generic;
using HarmonyLib;
using RimWorld;
using UnityEngine;
using Verse;

namespace LWM.DeepStorage
{
	// Token: 0x0200000E RID: 14
	[HarmonyPatch(typeof(Selector), "HandleMapClicks")]
	internal class Patch_HandleMapClicks
	{
		// Token: 0x06000040 RID: 64 RVA: 0x00005274 File Offset: 0x00003474
		private static bool Prefix(Selector __instance, List<object> ___selected)
		{
			if (Event.current.type == null && Event.current.button == 1 && ___selected.Count == 1 && !(___selected[0] is Pawn))
			{
				Thing thing = ___selected[0] as Thing;
				if (thing == null)
				{
					return true;
				}
				if (thing.Map == null)
				{
					return true;
				}
				if (thing.Position == IntVec3.Invalid)
				{
					return true;
				}
				if (!thing.Spawned)
				{
					return true;
				}
				if (thing.Map != Find.CurrentMap)
				{
					return true;
				}
				foreach (Thing thing2 in thing.Map.thingGrid.ThingsAt(thing.Position))
				{
					if (thing2 is Building_Storage)
					{
						__instance.ClearSelection();
						__instance.Select(thing2, true, true);
						Event.current.Use();
						return false;
					}
				}
				return true;
			}
			return true;
		}
	}
}
