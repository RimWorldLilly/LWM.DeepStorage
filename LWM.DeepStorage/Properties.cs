using System;
using System.Collections.Generic;
using HarmonyLib;
using RimWorld;
using Verse;

namespace LWM.DeepStorage
{
	// Token: 0x02000021 RID: 33
	public class Properties : CompProperties
	{
		// Token: 0x0600008B RID: 139 RVA: 0x00008291 File Offset: 0x00006491
		public Properties()
		{
			this.compClass = typeof(CompDeepStorage);
		}

		// Token: 0x0600008C RID: 140 RVA: 0x000082D0 File Offset: 0x000064D0
		public override IEnumerable<StatDrawEntry> SpecialDisplayStats(StatRequest req)
		{
			Properties.<SpecialDisplayStats>d__2 <SpecialDisplayStats>d__ = new Properties.<SpecialDisplayStats>d__2(-2);
			<SpecialDisplayStats>d__.<>4__this = this;
			<SpecialDisplayStats>d__.<>3__req = req;
			return <SpecialDisplayStats>d__;
		}

		// Token: 0x0600008D RID: 141 RVA: 0x000082E8 File Offset: 0x000064E8
		private string kg(float s)
		{
			if (this.altStat == null)
			{
				return TranslatorFormattedStringExtensions.Translate("LWM_DS_kg", s);
			}
			return TranslatorFormattedStringExtensions.Translate("LWM_DS_BulkEtcOf", s, this.altStat.label);
		}

		// Token: 0x0600008E RID: 142 RVA: 0x00008338 File Offset: 0x00006538
		public override void ResolveReferences(ThingDef parentDef)
		{
			base.ResolveReferences(parentDef);
			this.parent = parentDef;
			this.size = parentDef.Size.Area;
		}

		// Token: 0x1700000A RID: 10
		// (get) Token: 0x0600008F RID: 143 RVA: 0x00008368 File Offset: 0x00006568
		public string AllowedCategoriesString
		{
			get
			{
				if (this.categoriesString == null)
				{
					this.categoriesString = "";
					ThingDef thingDef = this.parent;
					ThingFilter thingFilter;
					if (thingDef == null)
					{
						thingFilter = null;
					}
					else
					{
						BuildingProperties building = thingDef.building;
						if (building == null)
						{
							thingFilter = null;
						}
						else
						{
							StorageSettings fixedStorageSettings = building.fixedStorageSettings;
							thingFilter = ((fixedStorageSettings != null) ? fixedStorageSettings.filter : null);
						}
					}
					ThingFilter thingFilter2 = thingFilter;
					if (thingFilter2 == null)
					{
						return "";
					}
					List<string> list = (List<string>)AccessTools.Field(typeof(ThingFilter), "categories").GetValue(thingFilter2);
					if (GenList.NullOrEmpty<string>(list))
					{
						return "";
					}
					foreach (string text in list)
					{
						if (this.categoriesString != "")
						{
							this.categoriesString += "\n";
						}
						this.categoriesString += DefDatabase<ThingCategoryDef>.GetNamed(text, true).LabelCap;
					}
				}
				return this.categoriesString;
			}
		}

		// Token: 0x1700000B RID: 11
		// (get) Token: 0x06000090 RID: 144 RVA: 0x00008478 File Offset: 0x00006678
		public string AllowedDefsString
		{
			get
			{
				if (this.defsString == null)
				{
					this.defsString = "";
					ThingDef thingDef = this.parent;
					ThingFilter thingFilter;
					if (thingDef == null)
					{
						thingFilter = null;
					}
					else
					{
						BuildingProperties building = thingDef.building;
						if (building == null)
						{
							thingFilter = null;
						}
						else
						{
							StorageSettings fixedStorageSettings = building.fixedStorageSettings;
							thingFilter = ((fixedStorageSettings != null) ? fixedStorageSettings.filter : null);
						}
					}
					ThingFilter thingFilter2 = thingFilter;
					if (thingFilter2 == null)
					{
						return "";
					}
					List<ThingDef> list = (List<ThingDef>)AccessTools.Field(typeof(ThingFilter), "thingDefs").GetValue(thingFilter2);
					if (GenList.NullOrEmpty<ThingDef>(list))
					{
						return "";
					}
					foreach (ThingDef thingDef2 in list)
					{
						if (this.defsString != "")
						{
							this.defsString += "\n";
						}
						this.defsString += thingDef2.LabelCap;
					}
				}
				return this.defsString;
			}
		}

		// Token: 0x1700000C RID: 12
		// (get) Token: 0x06000091 RID: 145 RVA: 0x00008584 File Offset: 0x00006784
		public string DisallowedString
		{
			get
			{
				if (this.disallowedString == null)
				{
					this.disallowedString = "";
					ThingDef thingDef = this.parent;
					ThingFilter thingFilter;
					if (thingDef == null)
					{
						thingFilter = null;
					}
					else
					{
						BuildingProperties building = thingDef.building;
						if (building == null)
						{
							thingFilter = null;
						}
						else
						{
							StorageSettings fixedStorageSettings = building.fixedStorageSettings;
							thingFilter = ((fixedStorageSettings != null) ? fixedStorageSettings.filter : null);
						}
					}
					ThingFilter thingFilter2 = thingFilter;
					if (thingFilter2 == null)
					{
						return "";
					}
					List<string> list = (List<string>)AccessTools.Field(typeof(ThingFilter), "disallowedCategories").GetValue(thingFilter2);
					if (!GenList.NullOrEmpty<string>(list))
					{
						foreach (string text in list)
						{
							if (this.disallowedString != "")
							{
								this.disallowedString += "\n";
							}
							this.disallowedString += DefDatabase<ThingCategoryDef>.GetNamed(text, true).LabelCap;
						}
					}
					List<ThingDef> list2 = (List<ThingDef>)AccessTools.Field(typeof(ThingFilter), "disallowedThingDefs").GetValue(thingFilter2);
					if (!GenList.NullOrEmpty<ThingDef>(list2))
					{
						foreach (ThingDef thingDef2 in list2)
						{
							if (this.defsString != "")
							{
								this.defsString += "\n";
							}
							this.defsString += thingDef2.LabelCap;
						}
					}
				}
				return this.disallowedString;
			}
		}

		// Token: 0x04000053 RID: 83
		private static StatCategoryDef DeepStorageCategory;

		// Token: 0x04000054 RID: 84
		public int minNumberStacks = 1;

		// Token: 0x04000055 RID: 85
		public int maxNumberStacks = 2;

		// Token: 0x04000056 RID: 86
		public int timeStoringTakes = 1000;

		// Token: 0x04000057 RID: 87
		public int minTimeStoringTakes = -1;

		// Token: 0x04000058 RID: 88
		public int additionalTimeEachStack;

		// Token: 0x04000059 RID: 89
		public int additionalTimeEachDef;

		// Token: 0x0400005A RID: 90
		public float additionalTimeStackSize;

		// Token: 0x0400005B RID: 91
		public List<ThingDef> quickStoringItems;

		// Token: 0x0400005C RID: 92
		public float maxTotalMass;

		// Token: 0x0400005D RID: 93
		public float maxMassOfStoredItem;

		// Token: 0x0400005E RID: 94
		public StatDef altStat;

		// Token: 0x0400005F RID: 95
		public bool showContents = true;

		// Token: 0x04000060 RID: 96
		public GuiOverlayType overlayType;

		// Token: 0x04000061 RID: 97
		public bool isSecure;

		// Token: 0x04000062 RID: 98
		public int size;

		// Token: 0x04000063 RID: 99
		public ThingDef parent;

		// Token: 0x04000064 RID: 100
		private string categoriesString;

		// Token: 0x04000065 RID: 101
		private string defsString;

		// Token: 0x04000066 RID: 102
		private string disallowedString;
	}
}
