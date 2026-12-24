using System;
using System.Collections.Generic;
using System.Reflection.Emit;
using HarmonyLib;
using RimWorld;
using Verse;

namespace LWM.DeepStorage
{
	// Token: 0x0200001C RID: 28
	internal static class Patch_TryFindBestBetterStoreCellFor
	{
		// Token: 0x06000060 RID: 96 RVA: 0x00006E12 File Offset: 0x00005012
		private static bool Prepare()
		{
			return Settings.checkOverCapacity && ModLister.GetActiveModWithIdentifier("spdskatr.projectrimfactory", false) == null && ModLister.GetActiveModWithIdentifier("zymex.prf.lite", false) == null && ModLister.GetActiveModWithIdentifier("Skullywag.ExtendedStorage", false) == null;
		}

		// Token: 0x06000061 RID: 97 RVA: 0x00006E4B File Offset: 0x0000504B
		private static IEnumerable<CodeInstruction> Transpiler(IEnumerable<CodeInstruction> instructions, ILGenerator generator)
		{
			Patch_TryFindBestBetterStoreCellFor.<Transpiler>d__1 <Transpiler>d__ = new Patch_TryFindBestBetterStoreCellFor.<Transpiler>d__1(-2);
			<Transpiler>d__.<>3__instructions = instructions;
			<Transpiler>d__.<>3__generator = generator;
			return <Transpiler>d__;
		}

		// Token: 0x06000062 RID: 98 RVA: 0x00006E64 File Offset: 0x00005064
		private static bool OverCapacity(Map map, Thing thing, ref StoragePriority storagePriority)
		{
			if (!thing.Spawned)
			{
				return false;
			}
			if (storagePriority == 0)
			{
				return false;
			}
			SlotGroup slotGroup = StoreUtility.GetSlotGroup(thing.Position, map);
			ThingWithComps thingWithComps = ((slotGroup != null) ? slotGroup.parent : null) as ThingWithComps;
			CompDeepStorage compDeepStorage = ((thingWithComps != null) ? thingWithComps.GetComp<CompDeepStorage>() : null);
			List<Thing> list;
			if (compDeepStorage == null)
			{
				list = map.thingGrid.ThingsListAt(thing.Position);
				int i = 0;
				while (i < list.Count)
				{
					if (list[i].def.EverStorable(false))
					{
						if (thing == list[i])
						{
							return false;
						}
						storagePriority = 0;
						return true;
					}
					else
					{
						i++;
					}
				}
				return false;
			}
			if (compDeepStorage.limitingFactorForItem > 0f && StatExtension.GetStatValue(thing, compDeepStorage.stat, true, -1) > compDeepStorage.limitingFactorForItem)
			{
				storagePriority = 0;
				return true;
			}
			float num = 0f;
			int num2 = 0;
			list = map.thingGrid.ThingsListAt(thing.Position);
			for (int j = 0; j < list.Count; j++)
			{
				Thing thing2 = list[j];
				if (thing == thing2)
				{
					return false;
				}
				if (thing2.def.EverStorable(false))
				{
					num2++;
					if (compDeepStorage.limitingTotalFactorForCell > 0f)
					{
						num += StatExtension.GetStatValue(thing2, compDeepStorage.stat, true, -1) * (float)thing2.stackCount;
						if (num > compDeepStorage.limitingTotalFactorForCell && num2 >= compDeepStorage.MinNumberStacks)
						{
							storagePriority = 0;
							return true;
						}
					}
					if (num2 >= compDeepStorage.MaxNumberStacks)
					{
						storagePriority = 0;
						return true;
					}
				}
			}
			return false;
		}
	}
}
