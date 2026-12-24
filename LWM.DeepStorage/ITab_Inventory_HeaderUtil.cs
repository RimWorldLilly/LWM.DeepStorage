using System;
using System.Collections.Generic;
using System.Text;
using RimWorld;
using Verse;

namespace LWM.DeepStorage
{
	// Token: 0x02000027 RID: 39
	public static class ITab_Inventory_HeaderUtil
	{
		// Token: 0x060000A2 RID: 162 RVA: 0x000093EC File Offset: 0x000075EC
		public static List<Thing> GetContentsHeader(this CompDeepStorage cds, out string header, out string tooltip)
		{
			ITab_Inventory_HeaderUtil.listOfStoredItems.Clear();
			ITab_Inventory_HeaderUtil.headerStringB.Length = 0;
			tooltip = null;
			bool flag = false;
			int num = 0;
			float num2 = 0f;
			int num3 = 0;
			int num4 = 0;
			foreach (IntVec3 intVec in (cds.parent as Building_Storage).AllSlotCells())
			{
				int num5 = 0;
				num++;
				foreach (Thing thing in cds.parent.Map.thingGrid.ThingsListAt(intVec))
				{
					if (thing.Spawned && thing.def.EverStorable(false))
					{
						ITab_Inventory_HeaderUtil.listOfStoredItems.Add(thing);
						num2 += StatExtension.GetStatValue(thing, cds.stat, true, -1) * (float)thing.stackCount;
						if (thing.def.stackLimit > 1)
						{
							flag = true;
						}
						num5++;
					}
				}
				if (num5 >= cds.MinNumberStacks)
				{
					num4++;
				}
				else
				{
					num3++;
				}
			}
			if (cds.limitingTotalFactorForCell > 0f)
			{
				if (cds.MinNumberStacks > 2)
				{
					if (num4 == num)
					{
						ITab_Inventory_HeaderUtil.headerStringB.Append(TranslatorFormattedStringExtensions.Translate("LWM.ContentsHeaderMaxMass", ITab_Inventory_HeaderUtil.listOfStoredItems.Count, TranslatorFormattedStringExtensions.Translate(flag ? "LWM.XStacks" : "LWM.XItems", cds.MaxNumberStacks * num), cds.stat.ToString().ToLower(), num2.ToString("0.##"), (cds.limitingTotalFactorForCell * (float)num).ToString("0.##")));
					}
					else if (num3 == num)
					{
						ITab_Inventory_HeaderUtil.headerStringB.Append(TranslatorFormattedStringExtensions.Translate("LWM.ContentsHeaderMinMax", ITab_Inventory_HeaderUtil.listOfStoredItems.Count, TranslatorFormattedStringExtensions.Translate(flag ? "LWM.XStacks" : "LWM.XItems", cds.MinNumberStacks * num), cds.MaxNumberStacks * num, cds.stat.ToString().ToLower(), num2.ToString("0.##")));
					}
					else if (flag)
					{
						ITab_Inventory_HeaderUtil.headerStringB.Append(TranslatorFormattedStringExtensions.Translate("LWM.ContentsHeaderStacksMax", ITab_Inventory_HeaderUtil.listOfStoredItems.Count, cds.MaxNumberStacks * num, cds.stat.ToString().ToLower(), num2.ToString("0.##")));
					}
					else
					{
						ITab_Inventory_HeaderUtil.headerStringB.Append(TranslatorFormattedStringExtensions.Translate("LWM.ContentsHeaderItemsMax", ITab_Inventory_HeaderUtil.listOfStoredItems.Count, cds.MaxNumberStacks * num, cds.stat.ToString().ToLower(), num2.ToString("0.##")));
					}
				}
				else
				{
					ITab_Inventory_HeaderUtil.headerStringB.Append(TranslatorFormattedStringExtensions.Translate("LWM.ContentsHeaderMaxMass", ITab_Inventory_HeaderUtil.listOfStoredItems.Count, TranslatorFormattedStringExtensions.Translate(flag ? "LWM.XStacks" : "LWM.XItems", cds.MaxNumberStacks * num), cds.stat.ToString().ToLower(), num2.ToString("0.##"), (cds.limitingTotalFactorForCell * (float)num).ToString("0.##")));
				}
			}
			else
			{
				ITab_Inventory_HeaderUtil.headerStringB.Append(TranslatorFormattedStringExtensions.Translate("LWM.ContentsHeaderMax", ITab_Inventory_HeaderUtil.listOfStoredItems.Count, TranslatorFormattedStringExtensions.Translate(flag ? "LWM.XStacks" : "LWM.XItems", cds.MaxNumberStacks * num), cds.stat.ToString().ToLower(), num2.ToString("0.##")));
			}
			if (cds.limitingFactorForItem > 0f)
			{
				ITab_Inventory_HeaderUtil.headerStringB.Append('\n').Append(TranslatorFormattedStringExtensions.Translate("LWM.ContentsHeaderMaxSize", cds.stat.ToString().ToLower(), cds.limitingFactorForItem.ToString("0.##")));
			}
			ITab_Inventory_HeaderUtil.AddPawnReservationsHeader((Building_Storage)cds.parent);
			header = ITab_Inventory_HeaderUtil.headerStringB.ToString();
			return ITab_Inventory_HeaderUtil.listOfStoredItems;
		}

		// Token: 0x060000A3 RID: 163 RVA: 0x000098C0 File Offset: 0x00007AC0
		public static List<Thing> GenericContentsHeader(Building_Storage storage, out string header, out string tooltip)
		{
			ITab_Inventory_HeaderUtil.headerStringB.Length = 0;
			ITab_Inventory_HeaderUtil.listOfStoredItems.Clear();
			tooltip = null;
			bool flag = false;
			float num = 0f;
			int num2 = 0;
			foreach (IntVec3 intVec in storage.AllSlotCells())
			{
				foreach (Thing thing in storage.Map.thingGrid.ThingsListAt(intVec))
				{
					if (thing.Spawned && thing.def.EverStorable(false))
					{
						ITab_Inventory_HeaderUtil.listOfStoredItems.Add(thing);
						num += StatExtension.GetStatValue(thing, StatDefOf.Mass, true, -1) * (float)thing.stackCount;
						if (thing.def.stackLimit > 1)
						{
							flag = true;
						}
					}
				}
				num2++;
			}
			ITab_Inventory_HeaderUtil.headerStringB.Append(TranslatorFormattedStringExtensions.Translate("LWM.ContentsHeaderMax", ITab_Inventory_HeaderUtil.listOfStoredItems.Count, TranslatorFormattedStringExtensions.Translate(flag ? "LWM.XStacks" : "LWM.XItems", num2), StatDefOf.Mass, num.ToString("0.##")));
			ITab_Inventory_HeaderUtil.AddPawnReservationsHeader(storage);
			header = ITab_Inventory_HeaderUtil.headerStringB.ToString();
			return ITab_Inventory_HeaderUtil.listOfStoredItems;
		}

		// Token: 0x060000A4 RID: 164 RVA: 0x00009A48 File Offset: 0x00007C48
		private static void AddPawnReservationsHeader(Building_Storage storage)
		{
			List<Pawn> list = storage.Map.mapPawns.SpawnedPawnsInFaction(Faction.OfPlayer);
			if (list.Count > 0)
			{
				ITab_Inventory_HeaderUtil.listOfReservingPawns.Clear();
				foreach (IntVec3 intVec in storage.AllSlotCells())
				{
					Pawn pawn = storage.Map.reservationManager.FirstRespectedReserver(intVec, list[0], null);
					if (pawn != null)
					{
						ITab_Inventory_HeaderUtil.listOfReservingPawns.Add(pawn.LabelShort);
					}
				}
				if (ITab_Inventory_HeaderUtil.listOfReservingPawns.Count > 0)
				{
					ITab_Inventory_HeaderUtil.headerStringB.Append('\n');
					if (ITab_Inventory_HeaderUtil.listOfReservingPawns.Count == 1)
					{
						ITab_Inventory_HeaderUtil.headerStringB.Append(TranslatorFormattedStringExtensions.Translate("LWM.ContentsHeaderPawnUsing", ITab_Inventory_HeaderUtil.listOfReservingPawns[0]));
						return;
					}
					ITab_Inventory_HeaderUtil.headerStringB.Append(TranslatorFormattedStringExtensions.Translate("LWM.ContentsHeaderPawnsUsing", string.Join(", ", ITab_Inventory_HeaderUtil.listOfReservingPawns.ToArray())));
				}
			}
		}

		// Token: 0x04000075 RID: 117
		private static List<Thing> listOfStoredItems = new List<Thing>();

		// Token: 0x04000076 RID: 118
		private static StringBuilder headerStringB = new StringBuilder();

		// Token: 0x04000077 RID: 119
		private static List<string> listOfReservingPawns = new List<string>();
	}
}
