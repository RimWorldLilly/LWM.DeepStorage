using System;
using System.Collections.Generic;
using IHoldMultipleThings;
using Multiplayer.API;
using RimWorld;
using Verse;

namespace LWM.DeepStorage
{
	// Token: 0x02000020 RID: 32
	public class CompDeepStorage : ThingComp, IExposable, global::IHoldMultipleThings.IHoldMultipleThings
	{
		// Token: 0x06000076 RID: 118 RVA: 0x00007AE3 File Offset: 0x00005CE3
		public override IEnumerable<Gizmo> CompGetGizmosExtra()
		{
			CompDeepStorage.<CompGetGizmosExtra>d__0 <CompGetGizmosExtra>d__ = new CompDeepStorage.<CompGetGizmosExtra>d__0(-2);
			<CompGetGizmosExtra>d__.<>4__this = this;
			return <CompGetGizmosExtra>d__;
		}

		// Token: 0x06000077 RID: 119 RVA: 0x00007AF4 File Offset: 0x00005CF4
		public override void Initialize(CompProperties props)
		{
			base.Initialize(props);
			if (((Properties)props).altStat != null)
			{
				this.stat = ((Properties)props).altStat;
			}
			if (((Properties)props).maxTotalMass > 0f)
			{
				this.limitingTotalFactorForCell = ((Properties)props).maxTotalMass + 0.0001f;
			}
			if (((Properties)props).maxMassOfStoredItem > 0f)
			{
				this.limitingFactorForItem = ((Properties)props).maxMassOfStoredItem + 0.0001f;
			}
		}

		// Token: 0x06000078 RID: 120 RVA: 0x00007B78 File Offset: 0x00005D78
		public void DirtyMapCache()
		{
			if (this.parent is Building_Storage && this.parent.Spawned)
			{
				MapComponentDS component = this.parent.Map.GetComponent<MapComponentDS>();
				foreach (IntVec3 intVec in (this.parent as Building_Storage).AllSlotCells())
				{
					component.DirtyCache(intVec);
				}
			}
		}

		// Token: 0x06000079 RID: 121 RVA: 0x00007BFC File Offset: 0x00005DFC
		public virtual int TimeStoringTakes(Map map, IntVec3 cell, Pawn pawn)
		{
			if (this.CdsProps.minTimeStoringTakes < 0)
			{
				return this.CdsProps.timeStoringTakes;
			}
			Thing thing;
			if (pawn == null)
			{
				thing = null;
			}
			else
			{
				Pawn_CarryTracker carryTracker = pawn.carryTracker;
				thing = ((carryTracker != null) ? carryTracker.CarriedThing : null);
			}
			Thing thing2 = thing;
			if (thing2 == null)
			{
				Log.Error("LWM.DeepStorage: null CarriedThing");
				return 0;
			}
			int num = this.CdsProps.minTimeStoringTakes;
			List<Thing> list = map.thingGrid.ThingsListAtFast(cell).FindAll((Thing x) => x.def.EverStorable(false));
			bool flag = list.Count > 0;
			for (int i = 0; i < list.Count; i++)
			{
				num += this.CdsProps.additionalTimeEachStack;
				if (this.CdsProps.additionalTimeEachDef > 0 && list[i].CanStackWith(thing2))
				{
					flag = false;
				}
			}
			if (this.CdsProps.additionalTimeEachDef > 0)
			{
				if (flag)
				{
					num += this.CdsProps.additionalTimeEachDef;
				}
				List<Thing> list2 = new List<Thing>(list);
				for (int j = 0; j < list2.Count; j++)
				{
					int k = j + 1;
					while (k < list2.Count)
					{
						if (list2[j].CanStackWith(list2[k]))
						{
							list2.RemoveAt(k);
						}
						else
						{
							k++;
						}
					}
				}
				if (list2.Count > 1)
				{
					num += this.CdsProps.additionalTimeEachDef * (list2.Count - 1);
				}
			}
			if (Settings.storingTimeConsidersStackSize && this.CdsProps.additionalTimeStackSize > 0f)
			{
				float num2 = 1f;
				if (thing2.def.smallVolume || (!GenList.NullOrEmpty<ThingDef>(this.CdsProps.quickStoringItems) && this.CdsProps.quickStoringItems.Contains(thing2.def)))
				{
					num2 = 0.05f;
				}
				num += (int)(this.CdsProps.additionalTimeStackSize * (float)pawn.carryTracker.CarriedThing.stackCount * num2);
			}
			return num;
		}

		// Token: 0x0600007A RID: 122 RVA: 0x00007DF7 File Offset: 0x00005FF7
		public virtual int CapacityToStoreThingAt(Thing thing, Map map, IntVec3 cell)
		{
			return map.GetComponent<MapComponentDS>().CapacityToStoreItemAt(this, thing, cell);
		}

		// Token: 0x0600007B RID: 123 RVA: 0x00007E08 File Offset: 0x00006008
		public virtual int CapacityToStoreThingAtDirect(Thing thing, Map map, IntVec3 cell)
		{
			int num = 0;
			if (this.limitingFactorForItem > 0f && StatExtension.GetStatValue(thing, this.stat, true, -1) > this.limitingFactorForItem)
			{
				return 0;
			}
			float num2 = 0f;
			int num3 = 0;
			foreach (Thing thing2 in map.thingGrid.ThingsListAt(cell))
			{
				if (thing2.def.EverStorable(false))
				{
					num3++;
					if (this.limitingTotalFactorForCell > 0f)
					{
						num2 += StatExtension.GetStatValue(thing2, this.stat, true, -1) * (float)thing2.stackCount;
						if (num2 > this.limitingTotalFactorForCell && num3 >= this.MinNumberStacks)
						{
							return 0;
						}
					}
					if (thing2 == thing)
					{
						if (num3 > this.MaxNumberStacks)
						{
							return 0;
						}
						return thing.stackCount;
					}
					else if (thing2.CanStackWith(thing) && thing2.stackCount < thing2.def.stackLimit)
					{
						num += thing2.def.stackLimit - thing2.stackCount;
					}
				}
			}
			if (this.limitingTotalFactorForCell <= 0f)
			{
				if (this.MaxNumberStacks > num3)
				{
					num += (this.MaxNumberStacks - num3) * thing.def.stackLimit;
				}
				return num;
			}
			if (num3 <= this.MinNumberStacks)
			{
				num += (this.MinNumberStacks - num3) * thing.def.stackLimit;
				num2 += (float)(this.MinNumberStacks - num3) * StatExtension.GetStatValue(thing, this.stat, true, -1) * (float)thing.def.stackLimit;
				num3 = this.MinNumberStacks;
			}
			float num4 = this.limitingTotalFactorForCell - num2;
			if (num4 > 0f)
			{
				if (num3 < this.MaxNumberStacks)
				{
					num += Math.Min((this.MaxNumberStacks - num3) * thing.def.stackLimit, (int)(num4 / StatExtension.GetStatValue(thing, this.stat, true, -1)));
				}
				return num;
			}
			if (num3 <= this.MinNumberStacks)
			{
				return num;
			}
			return 0;
		}

		// Token: 0x0600007C RID: 124 RVA: 0x00008020 File Offset: 0x00006220
		public bool CapacityAt(Thing thing, IntVec3 cell, Map map, out int capacity)
		{
			capacity = map.GetComponent<MapComponentDS>().CapacityToStoreItemAt(this, thing, cell);
			return capacity > 0;
		}

		// Token: 0x0600007D RID: 125 RVA: 0x00008039 File Offset: 0x00006239
		public bool StackableAt(Thing thing, IntVec3 cell, Map map)
		{
			return map.GetComponent<MapComponentDS>().CanStoreItemAt(this, thing, cell);
		}

		// Token: 0x0600007E RID: 126 RVA: 0x0000804C File Offset: 0x0000624C
		public override void PostExposeData()
		{
			Scribe_Values.Look<int?>(ref this.maxNumberStacks, "LWM_DS_DSU_maxNumberStacks", null, false);
		}

		// Token: 0x0600007F RID: 127 RVA: 0x00008074 File Offset: 0x00006274
		public void ExposeData()
		{
			this.PostExposeData();
			Scribe_References.Look<ThingWithComps>(ref this.parent, "LWM_DS_Comp_Parent", false);
			string text = null;
			if (Scribe.mode == 1)
			{
				Properties cdsProps = this.CdsProps;
				text = ((cdsProps != null) ? cdsProps.parent.defName : null);
				Scribe_Values.Look<string>(ref text, "LWM_DS_Comp_CdsPropDefName", null, false);
			}
			if (Scribe.mode == 2)
			{
				Scribe_Values.Look<string>(ref text, "LWM_DS_Comp_CdsPropDefName", null, false);
				this.props = DefDatabase<ThingDef>.GetNamed(text, true).GetCompProperties<Properties>();
			}
		}

		// Token: 0x17000006 RID: 6
		// (get) Token: 0x06000080 RID: 128 RVA: 0x000080F0 File Offset: 0x000062F0
		public Properties CdsProps
		{
			get
			{
				return (Properties)this.props;
			}
		}

		// Token: 0x17000007 RID: 7
		// (get) Token: 0x06000081 RID: 129 RVA: 0x000080FD File Offset: 0x000062FD
		public int MinNumberStacks
		{
			get
			{
				return this.CdsProps.minNumberStacks;
			}
		}

		// Token: 0x17000008 RID: 8
		// (get) Token: 0x06000082 RID: 130 RVA: 0x0000810C File Offset: 0x0000630C
		// (set) Token: 0x06000083 RID: 131 RVA: 0x0000813C File Offset: 0x0000633C
		public int MaxNumberStacks
		{
			get
			{
				int? num = this.maxNumberStacks;
				if (num == null)
				{
					return this.CdsProps.maxNumberStacks;
				}
				return num.GetValueOrDefault();
			}
			set
			{
				int? num = ((value == this.CdsProps.maxNumberStacks) ? null : new int?(value));
				IStorageGroupMember storageGroupMember = this.parent as IStorageGroupMember;
				if (storageGroupMember != null && storageGroupMember.Group != null)
				{
					using (IEnumerator<CompDeepStorage> enumerator = DSStorageGroupUtility.GetDSCompsFromGroup(storageGroupMember.Group).GetEnumerator())
					{
						while (enumerator.MoveNext())
						{
							CompDeepStorage compDeepStorage = enumerator.Current;
							compDeepStorage.SetMaxNumberStacksDirect(num);
						}
						return;
					}
				}
				this.SetMaxNumberStacksDirect(num);
			}
		}

		// Token: 0x06000084 RID: 132 RVA: 0x000081CC File Offset: 0x000063CC
		[SyncMethod(0)]
		public void SetMaxNumberStacksDirect(int? n)
		{
			this.maxNumberStacks = n;
			this.DirtyMapCache();
		}

		// Token: 0x17000009 RID: 9
		// (get) Token: 0x06000085 RID: 133 RVA: 0x000081DB File Offset: 0x000063DB
		public virtual bool ShowContents
		{
			get
			{
				return this.CdsProps.showContents;
			}
		}

		// Token: 0x06000086 RID: 134 RVA: 0x000081E8 File Offset: 0x000063E8
		public void ResetSettings()
		{
			IStorageGroupMember storageGroupMember = this.parent as IStorageGroupMember;
			if (storageGroupMember != null && storageGroupMember.Group != null)
			{
				using (IEnumerator<CompDeepStorage> enumerator = DSStorageGroupUtility.GetDSCompsFromGroup(storageGroupMember.Group).GetEnumerator())
				{
					while (enumerator.MoveNext())
					{
						CompDeepStorage compDeepStorage = enumerator.Current;
						compDeepStorage.ResetSettingsDirect();
					}
					return;
				}
			}
			this.ResetSettingsDirect();
		}

		// Token: 0x06000087 RID: 135 RVA: 0x00008254 File Offset: 0x00006454
		[SyncMethod(0)]
		public void ResetSettingsDirect()
		{
			this.maxNumberStacks = null;
			this.DirtyMapCache();
		}

		// Token: 0x06000088 RID: 136 RVA: 0x00008268 File Offset: 0x00006468
		public void CopySettingsFrom(CompDeepStorage other)
		{
			this.SetMaxNumberStacksDirect(other.maxNumberStacks);
		}

		// Token: 0x0400004F RID: 79
		private int? maxNumberStacks;

		// Token: 0x04000050 RID: 80
		public StatDef stat = StatDefOf.Mass;

		// Token: 0x04000051 RID: 81
		public float limitingFactorForItem;

		// Token: 0x04000052 RID: 82
		public float limitingTotalFactorForCell;
	}
}
