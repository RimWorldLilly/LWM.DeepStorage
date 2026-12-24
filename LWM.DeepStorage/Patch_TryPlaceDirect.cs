using System;
using System.Collections.Generic;
using RimWorld;
using Verse;

namespace LWM.DeepStorage
{
	// Token: 0x02000013 RID: 19
	internal class Patch_TryPlaceDirect
	{
		// Token: 0x06000052 RID: 82 RVA: 0x00006065 File Offset: 0x00004265
		private static void Prefix(ref Thing __state, Thing thing, IntVec3 loc)
		{
			__state = thing;
		}

		// Token: 0x06000053 RID: 83 RVA: 0x0000606C File Offset: 0x0000426C
		private static void Postfix(ref bool __result, Thing __state, IntVec3 loc, Map map, ref Thing resultingThing, Action<Thing, int> placedAction)
		{
			SlotGroup slotGroup = StoreUtility.GetSlotGroup(loc, map);
			if (slotGroup == null || !(((slotGroup != null) ? slotGroup.parent : null) is ThingWithComps) || ThingCompUtility.TryGetComp<CompDeepStorage>((ThingWithComps)slotGroup.parent) == null)
			{
				return;
			}
			if (resultingThing != null)
			{
				Utils.TidyStacksOf(resultingThing);
				return;
			}
			List<Thing> list = map.thingGrid.ThingsListAt(loc);
			int maxNumberStacks = ((ThingWithComps)slotGroup.parent).GetComp<CompDeepStorage>().MaxNumberStacks;
			int num = 0;
			for (int i = 0; i < list.Count; i++)
			{
				Thing thing = list[i];
				if (thing.def.EverStorable(false))
				{
					num++;
					if (num != 1 && thing.CanStackWith(__state) && thing.stackCount < thing.def.stackLimit)
					{
						int stackCount = __state.stackCount;
						if (thing.TryAbsorbStack(__state, true))
						{
							resultingThing = thing;
							if (placedAction != null)
							{
								placedAction(thing, stackCount);
							}
							Utils.TidyStacksOf(thing);
							__result = true;
							return;
						}
						if (placedAction != null && stackCount != __state.stackCount)
						{
							placedAction(thing, stackCount - __state.stackCount);
						}
					}
				}
			}
			if (num >= maxNumberStacks)
			{
				__result = false;
				return;
			}
			while (__state.stackCount > __state.def.stackLimit)
			{
				Thing thing2 = __state.SplitOff(__state.def.stackLimit);
				resultingThing = GenSpawn.Spawn(thing2, loc, map, 0);
				if (placedAction != null)
				{
					placedAction(thing2, thing2.stackCount);
				}
				num++;
				if (num >= maxNumberStacks)
				{
					__result = false;
					return;
				}
			}
			resultingThing = GenSpawn.Spawn(__state, loc, map, 0);
			__result = true;
			if (placedAction != null)
			{
				placedAction(__state, __state.stackCount);
			}
			Utils.TidyStacksOf(resultingThing);
		}
	}
}
