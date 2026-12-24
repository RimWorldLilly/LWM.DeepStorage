using System;
using System.Collections.Generic;
using System.Linq;
using Multiplayer.API;
using RimWorld;
using Verse;

namespace LWM.DeepStorage
{
	// Token: 0x0200002D RID: 45
	public class MapComponentDS : MapComponent
	{
		// Token: 0x060000AD RID: 173 RVA: 0x00009D3B File Offset: 0x00007F3B
		public MapComponentDS(Map map)
			: base(map)
		{
			this.cache = new Dictionary<IntVec3, MapComponentDS.CellCache>();
			this.settingsForBlueprintsAndFrames = new Dictionary<ThingWithComps, CompDeepStorage>();
		}

		// Token: 0x060000AE RID: 174 RVA: 0x00009D5C File Offset: 0x00007F5C
		public override void ExposeData()
		{
			base.ExposeData();
			Scribe_Collections.Look<ThingWithComps, CompDeepStorage>(ref this.settingsForBlueprintsAndFrames, "LWMDS_settingsForBPandFrames", 3, 2, ref this.tmpExposeKeyList, ref this.tmpExposeValueList, true, false, false);
		}

		// Token: 0x060000AF RID: 175 RVA: 0x00009D90 File Offset: 0x00007F90
		public void DirtyCache(IntVec3 cell)
		{
			this.cache.Remove(cell);
		}

		// Token: 0x060000B0 RID: 176 RVA: 0x00009D9F File Offset: 0x00007F9F
		public void DirtyEntireCache()
		{
			this.cache.Clear();
		}

		// Token: 0x060000B1 RID: 177 RVA: 0x00009DAC File Offset: 0x00007FAC
		[SyncMethod(0)]
		public void UpdateCache(IntVec3 cell, CompDeepStorage cds)
		{
			this.cache[cell] = new MapComponentDS.CellCache(this.map, cell, cds);
		}

		// Token: 0x060000B2 RID: 178 RVA: 0x00009DC8 File Offset: 0x00007FC8
		public bool CanStoreItemAt(Thing item, IntVec3 cell)
		{
			Building building = this.map.edificeGrid[cell];
			CompDeepStorage compDeepStorage = ((building != null) ? building.GetComp<CompDeepStorage>() : null);
			if (compDeepStorage == null)
			{
				string[] array = new string[5];
				array[0] = "LWM.DeepStorage: Tried to check for capacity at ";
				int num = 1;
				IntVec3 intVec = cell;
				array[num] = intVec.ToString();
				array[2] = " for ";
				array[3] = ((item != null) ? item.ToString() : null);
				array[4] = " but there is no CompDeepStorage??";
				Log.Warning(string.Concat(array));
				return false;
			}
			return this.CanStoreItemAt(compDeepStorage, item, cell);
		}

		// Token: 0x060000B3 RID: 179 RVA: 0x00009E4C File Offset: 0x0000804C
		public bool CanStoreItemAt(CompDeepStorage cds, Thing item, IntVec3 cell)
		{
			if (!this.cache.ContainsKey(cell))
			{
				this.UpdateCache(cell, cds);
			}
			if (this.cache.ContainsKey(cell))
			{
				return this.cache[cell].CanStoreAny(item, cds);
			}
			return cds.CapacityToStoreThingAtDirect(item, this.map, cell) > 0;
		}

		// Token: 0x060000B4 RID: 180 RVA: 0x00009EA4 File Offset: 0x000080A4
		public int CapacityToStoreItemAt(Thing item, IntVec3 cell)
		{
			Building building = this.map.edificeGrid[cell];
			CompDeepStorage compDeepStorage = ((building != null) ? building.GetComp<CompDeepStorage>() : null);
			if (compDeepStorage == null)
			{
				string[] array = new string[5];
				array[0] = "LWM.DeepStorage: Tried to check the capacity at ";
				int num = 1;
				IntVec3 intVec = cell;
				array[num] = intVec.ToString();
				array[2] = " for ";
				array[3] = ((item != null) ? item.ToString() : null);
				array[4] = " but there is no CompDeepStorage??";
				Log.Warning(string.Concat(array));
				return 0;
			}
			return this.CapacityToStoreItemAt(compDeepStorage, item, cell);
		}

		// Token: 0x060000B5 RID: 181 RVA: 0x00009F28 File Offset: 0x00008128
		public int CapacityToStoreItemAt(CompDeepStorage cds, Thing item, IntVec3 cell)
		{
			if (!this.cache.ContainsKey(cell))
			{
				this.UpdateCache(cell, cds);
			}
			if (this.cache.ContainsKey(cell))
			{
				return this.cache[cell].CanStoreThisMany(item, cds);
			}
			return cds.CapacityToStoreThingAtDirect(item, this.map, cell);
		}

		// Token: 0x060000B6 RID: 182 RVA: 0x00009F7C File Offset: 0x0000817C
		public int EmptyStacksAt(CompDeepStorage cds, IntVec3 cell)
		{
			if (!this.cache.ContainsKey(cell))
			{
				this.UpdateCache(cell, cds);
			}
			if (this.cache.ContainsKey(cell))
			{
				return this.cache[cell].EmptyStacks;
			}
			return cds.parent.def.size.Area * cds.MaxNumberStacks - StoreUtility.GetSlotGroup(cds.parent).HeldThingsCount;
		}

		// Token: 0x060000B7 RID: 183 RVA: 0x00009FEC File Offset: 0x000081EC
		public string Debug(IntVec3 cell)
		{
			Map map = this.map;
			CompDeepStorage compDeepStorage;
			if (map == null)
			{
				compDeepStorage = null;
			}
			else
			{
				Building building = map.edificeGrid[cell];
				compDeepStorage = ((building != null) ? building.GetComp<CompDeepStorage>() : null);
			}
			CompDeepStorage compDeepStorage2 = compDeepStorage;
			if (compDeepStorage2 == null)
			{
				return "";
			}
			if (!this.cache.ContainsKey(cell))
			{
				return "No Cache for this cell";
			}
			return this.cache[cell].Debug(compDeepStorage2);
		}

		// Token: 0x04000079 RID: 121
		private Dictionary<IntVec3, MapComponentDS.CellCache> cache;

		// Token: 0x0400007A RID: 122
		public Dictionary<ThingWithComps, CompDeepStorage> settingsForBlueprintsAndFrames;

		// Token: 0x0400007B RID: 123
		private List<ThingWithComps> tmpExposeKeyList;

		// Token: 0x0400007C RID: 124
		private List<CompDeepStorage> tmpExposeValueList;

		// Token: 0x02000064 RID: 100
		private class CellCache
		{
			// Token: 0x060001AA RID: 426 RVA: 0x0000F033 File Offset: 0x0000D233
			public CellCache(Map map, IntVec3 cell, CompDeepStorage cds)
			{
				this.Update(map, cell, cds);
			}

			// Token: 0x060001AB RID: 427 RVA: 0x0000F050 File Offset: 0x0000D250
			public void Update(Map map, IntVec3 cell)
			{
				Building building = map.edificeGrid[cell];
				CompDeepStorage compDeepStorage = ((building != null) ? ThingCompUtility.TryGetComp<CompDeepStorage>(building) : null);
				if (compDeepStorage == null)
				{
					return;
				}
				this.Update(map, cell, compDeepStorage);
			}

			// Token: 0x060001AC RID: 428 RVA: 0x0000F084 File Offset: 0x0000D284
			public void Update(Map map, IntVec3 cell, CompDeepStorage cds)
			{
				this.massStored = 0f;
				this.emptyStacks = cds.MaxNumberStacks;
				this.notFull.Clear();
				foreach (Thing thing in from t in map.thingGrid.ThingsAt(cell)
					where t.def.EverStorable(false)
					select t)
				{
					this.massStored += StatExtension.GetStatValue(thing, cds.stat, true, -1) * (float)thing.stackCount;
					if (thing.stackCount < thing.def.stackLimit)
					{
						this.notFull.Add(thing);
					}
					this.emptyStacks--;
					if (this.massStored > cds.limitingTotalFactorForCell || this.emptyStacks < 0)
					{
						map.listerHaulables.Notify_Spawned(thing);
					}
				}
			}

			// Token: 0x1700002F RID: 47
			// (get) Token: 0x060001AD RID: 429 RVA: 0x0000F18C File Offset: 0x0000D38C
			public int EmptyStacks
			{
				get
				{
					return this.emptyStacks;
				}
			}

			// Token: 0x060001AE RID: 430 RVA: 0x0000F194 File Offset: 0x0000D394
			public bool CanStoreAny(Thing t, CompDeepStorage cds)
			{
				if (cds.limitingTotalFactorForCell > 0f || cds.limitingFactorForItem > 0f)
				{
					float statValue = StatExtension.GetStatValue(t, cds.stat, true, -1);
					if (cds.limitingFactorForItem > 0f && statValue > cds.limitingFactorForItem)
					{
						return false;
					}
					if (cds.limitingTotalFactorForCell > 0f && this.massStored + statValue > cds.limitingTotalFactorForCell)
					{
						return cds.MinNumberStacks > 1 && cds.MaxNumberStacks - this.emptyStacks < cds.MinNumberStacks;
					}
				}
				if (this.emptyStacks > 0)
				{
					return true;
				}
				foreach (Thing thing in this.notFull)
				{
					if (t.CanStackWith(thing))
					{
						return true;
					}
				}
				return false;
			}

			// Token: 0x060001AF RID: 431 RVA: 0x0000F284 File Offset: 0x0000D484
			public int CanStoreThisMany(Thing t, CompDeepStorage cds)
			{
				int num = 0;
				float num2 = 0f;
				if (cds.limitingFactorForItem > 0f || cds.limitingTotalFactorForCell > 0f)
				{
					num2 = StatExtension.GetStatValue(t, cds.stat, true, -1);
					if (cds.limitingFactorForItem > 0f && num2 > cds.limitingFactorForItem)
					{
						return 0;
					}
				}
				foreach (Thing thing in this.notFull)
				{
					if (t.CanStackWith(thing))
					{
						num += thing.def.stackLimit - thing.stackCount;
					}
				}
				if (cds.limitingTotalFactorForCell > 0f)
				{
					int num3 = (int)((cds.limitingTotalFactorForCell - this.massStored) / num2);
					if (cds.MinNumberStacks > 1)
					{
						int num4 = cds.MaxNumberStacks - this.emptyStacks;
						if (num4 <= cds.MinNumberStacks)
						{
							int num5 = (cds.MinNumberStacks - num4) * t.def.stackLimit + num;
							if (num5 >= num3)
							{
								return num5;
							}
						}
					}
					return Math.Min(num3, this.emptyStacks * t.def.stackLimit + num);
				}
				return this.emptyStacks * t.def.stackLimit + num;
			}

			// Token: 0x060001B0 RID: 432 RVA: 0x0000F3CC File Offset: 0x0000D5CC
			public string Debug(CompDeepStorage cds)
			{
				return string.Concat(new string[]
				{
					"Cache:\nStacks: ",
					(cds.MaxNumberStacks - this.emptyStacks).ToString(),
					"/",
					cds.MaxNumberStacks.ToString(),
					"; ",
					this.emptyStacks.ToString(),
					" empty\nTotal mass: ",
					this.massStored.ToString(),
					"/",
					cds.limitingTotalFactorForCell.ToString()
				});
			}

			// Token: 0x0400014E RID: 334
			private float massStored;

			// Token: 0x0400014F RID: 335
			private int emptyStacks;

			// Token: 0x04000150 RID: 336
			private List<Thing> notFull = new List<Thing>();
		}
	}
}
