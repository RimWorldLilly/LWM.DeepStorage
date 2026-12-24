using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using RimWorld;
using UnityEngine;
using Verse;

namespace LWM.DeepStorage
{
	// Token: 0x02000006 RID: 6
	public class Dialog_DS_Settings : Window
	{
		// Token: 0x06000015 RID: 21 RVA: 0x000039D4 File Offset: 0x00001BD4
		public Dialog_DS_Settings()
			: base(null)
		{
			this.forcePause = true;
			this.doCloseX = true;
			this.doCloseButton = false;
			this.closeOnClickedOutside = true;
			this.absorbInputAroundWindow = true;
		}

		// Token: 0x17000004 RID: 4
		// (get) Token: 0x06000016 RID: 22 RVA: 0x00003A21 File Offset: 0x00001C21
		public override Vector2 InitialSize
		{
			get
			{
				return new Vector2(900f, 700f);
			}
		}

		// Token: 0x06000017 RID: 23 RVA: 0x00003A34 File Offset: 0x00001C34
		public override void DoWindowContents(Rect inRect)
		{
			Rect rect = GenUI.ContractedBy(new Rect(0f, 0f, inRect.width, inRect.height - (Window.CloseButSize.y + 10f)), 10f);
			bool flag = this.totalContentHeight > rect.height;
			Rect rect2;
			rect2..ctor(0f, 0f, rect.width - (flag ? 18f : 0f), this.totalContentHeight);
			Widgets.DrawHighlight(rect);
			Widgets.BeginScrollView(rect, ref this.scrollPosition, rect2, true);
			float num = 0f;
			Rect rect3;
			rect3..ctor(0f, num, rect2.width, 22f);
			Widgets.CheckboxLabeled(rect3, Translator.Translate("LWMDSperDSUturnOn"), ref Settings.allowPerDSUSettings, false, null, null, false, false);
			TooltipHandler.TipRegion(rect3, Translator.Translate("LWMDSperDSUturnOnDesc"));
			num += 23f;
			if (!Settings.allowPerDSUSettings)
			{
				rect3..ctor(5f, num, rect2.width - 10f, 22f);
				Widgets.Label(rect3, Translator.Translate("LWMDSperDSUWarning"));
				num += 22f;
			}
			Widgets.DrawLineHorizontal(0f, num, rect2.width);
			num += 10f;
			GenUI.SetLabelAlign(3);
			Texture2D texture2D = ContentFinder<Texture2D>.Get("UI/Widgets/ButtonBG", true);
			Texture2D texture2D2 = ContentFinder<Texture2D>.Get("UI/Widgets/ButtonBGMouseover", true);
			Texture2D texture2D3 = ContentFinder<Texture2D>.Get("UI/Widgets/ButtonBGClick", true);
			foreach (ThingDef thingDef in Settings.AllDeepStorageUnits.ToList<ThingDef>())
			{
				try
				{
					if (thingDef.defName == null)
					{
						Log.Error("LWM.DeepStorage: null defName - this should never happen, but may be due to a broken mod");
					}
					else
					{
						bool flag2 = !this.tracker.HasDefaultValueFor(thingDef.defName, "def") && (this.unitsToBeDisabled == null || !this.unitsToBeDisabled.Contains(thingDef));
						bool flag3 = flag2;
						Rect rect4;
						rect4..ctor(5f, num, 22f, 22f);
						TooltipHandler.TipRegion(rect4, "TODO: Add description. But basically, you can disable some units and they won't show up in game.\n\nVERY likely to cause unimportant errors in saved games.");
						Widgets.Checkbox(rect4.x, rect4.y, ref flag2, 22f, false, true, null, null);
						if (!flag2 && flag3)
						{
							if (this.unitsToBeDisabled == null)
							{
								this.unitsToBeDisabled = new HashSet<ThingDef>();
							}
							this.unitsToBeDisabled.Add(thingDef);
						}
						if (flag2 && !flag3)
						{
							if (this.unitsToBeDisabled != null && this.unitsToBeDisabled.Contains(thingDef))
							{
								this.unitsToBeDisabled.Remove(thingDef);
							}
							if (this.tracker.HasDefaultValueFor(thingDef.defName, "def"))
							{
								this.tracker.Remove(thingDef.defName, "def");
							}
							if (!DefDatabase<ThingDef>.AllDefsListForReading.Contains(thingDef))
							{
								Dialog_DS_Settings.ReturnDefToUse(thingDef);
							}
						}
						rect3 = new Rect(32f, num, rect2.width * 2f / 3f - 12f - 22f, 22f);
						Texture2D texture2D4 = texture2D;
						if (Mouse.IsOver(rect3))
						{
							texture2D4 = texture2D2;
							if (Input.GetMouseButton(0))
							{
								texture2D4 = texture2D3;
							}
						}
						Widgets.DrawAtlas(rect3, texture2D4);
						Widgets.Label(rect3, thingDef.label + " (defName: " + thingDef.defName + ")");
						if (Widgets.ButtonInvisible(rect3, true))
						{
							Find.WindowStack.Add(new Dialog_DS_Settings.Dialog_DSU_Settings(thingDef));
						}
						rect3 = new Rect(rect2.width * 2f / 3f + 2f, num, rect2.width / 3f - 7f, 22f);
						if (this.tracker.IsChanged(thingDef.defName) && Widgets.ButtonText(rect3, Translator.Translate("ResetBinding"), true, true, true, null))
						{
							Dialog_DS_Settings.ResetDSUToDefaults(thingDef.defName);
						}
						num += 24f;
					}
				}
				catch (Exception ex)
				{
					num += 24f;
					Widgets.Label(new Rect(5f, num, 22f, rect2.width - 10f), "Error with unit " + thingDef.defName + "; see logs");
					string text = "LWM.DeepStorage: error occured with ";
					string defName = thingDef.defName;
					string text2 = ":\n";
					Exception ex2 = ex;
					Log.Warning(text + defName + text2 + ((ex2 != null) ? ex2.ToString() : null));
					num += 24f;
				}
			}
			GenUI.ResetLabelAlign();
			Widgets.EndScrollView();
			rect3..ctor(inRect.width / 2f - Window.CloseButSize.x / 2f, inRect.height - Window.CloseButSize.y - 5f, Window.CloseButSize.x, Window.CloseButSize.y);
			if (Widgets.ButtonText(rect3, Translator.Translate("CloseButton"), true, true, true, null))
			{
				if (this.unitsToBeDisabled != null && this.unitsToBeDisabled.Count > 0)
				{
					foreach (ThingDef thingDef2 in this.unitsToBeDisabled)
					{
						Dialog_DS_Settings.RemoveDefFromUse(thingDef2);
						this.tracker.AddDefaultValue(thingDef2.defName, "def", thingDef2);
					}
					this.unitsToBeDisabled = null;
				}
				this.Close(true);
			}
			rect3..ctor(10f, inRect.height - Window.CloseButSize.y - 5f, 2f * Window.CloseButSize.x, Window.CloseButSize.y);
			if (this.tracker.HasAnyDefaultValues && Widgets.ButtonText(rect3, Translator.Translate("LWM.ResetAllToDefault"), true, true, true, null))
			{
				Dialog_DS_Settings.ResetAllToDefaults();
			}
			this.totalContentHeight = num;
		}

		// Token: 0x06000018 RID: 24 RVA: 0x00004074 File Offset: 0x00002274
		private static void RemoveDefFromUse(ThingDef def)
		{
			typeof(DefDatabase).MakeGenericType(new Type[] { typeof(ThingDef) }).GetMethod("Remove", BindingFlags.Static | BindingFlags.NonPublic).Invoke(null, new object[] { def });
			DefDatabase<ThingDef>.AllDefsListForReading.Remove(def);
			if (DefDatabase<ThingDef>.GetNamed(def.defName, false) != null)
			{
				Log.Error("Tried to remove " + def.defName + " from DefDatabase, but it's stil there???");
			}
			if (def.designationCategory != null)
			{
				def.designationCategory.AllResolvedDesignators.RemoveAll((Designator x) => x is Designator_Build && ((Designator_Build)x).PlacingDef == def);
			}
		}

		// Token: 0x06000019 RID: 25 RVA: 0x00004144 File Offset: 0x00002344
		private static void ReturnDefToUse(ThingDef def)
		{
			DefDatabase<ThingDef>.AllDefsListForReading.Add(def);
			if (def.designationCategory != null)
			{
				def.designationCategory.AllResolvedDesignators.Add(new Designator_Build(def));
			}
		}

		// Token: 0x0600001A RID: 26 RVA: 0x00004170 File Offset: 0x00002370
		private static void ResetDSUToDefaults(string resetDefName)
		{
			string text = resetDefName;
			bool flag = resetDefName == null || resetDefName == "";
			string text2;
			object obj;
			while ((flag && Settings.defTracker.GetFirstDefaultValue(out text, out text2, out obj)) || Settings.defTracker.GetFirstDefaultValueFor(text, out text2, out obj))
			{
				ThingDef thingDef = DefDatabase<ThingDef>.GetNamed(text, false);
				if (thingDef == null)
				{
					ThingDef defaultValue = Settings.defTracker.GetDefaultValue<ThingDef>(text, "def", thingDef);
					if (defaultValue == null)
					{
						Log.Warning("LWM.DeepStorage: Tried to change mod setting for " + text + " but could not find def.\nClear your settings to remove this error.");
						Settings.defTracker.Remove(text, text2);
						continue;
					}
					thingDef = defaultValue;
					Dialog_DS_Settings.ReturnDefToUse(thingDef);
					Settings.defTracker.Remove(text, "def");
					if (text2 == "def")
					{
						continue;
					}
				}
				if (text2 == "label")
				{
					thingDef.label = (string)obj;
				}
				else if (text2 == "maxNumStacks")
				{
					thingDef.GetCompProperties<Properties>().maxNumberStacks = (int)obj;
				}
				else if (text2 == "maxTotalMass")
				{
					thingDef.GetCompProperties<Properties>().maxTotalMass = (float)obj;
				}
				else if (text2 == "maxMassStoredItem")
				{
					thingDef.GetCompProperties<Properties>().maxMassOfStoredItem = (float)obj;
				}
				else if (text2 == "showContents")
				{
					thingDef.GetCompProperties<Properties>().showContents = (bool)obj;
				}
				else if (text2 == "storagePriority")
				{
					thingDef.building.defaultStorageSettings.Priority = (StoragePriority)obj;
				}
				else if (text2 == "overlayType")
				{
					thingDef.GetCompProperties<Properties>().overlayType = (GuiOverlayType)obj;
				}
				else if (text2 == "filter")
				{
					thingDef.building.fixedStorageSettings.filter = (ThingFilter)obj;
				}
				else if (text2 == "def")
				{
					Dialog_DS_Settings.ReturnDefToUse(thingDef);
				}
				else
				{
					Log.Error("LWM.DeepStorage: FAILED TO RESET OPTION TO DEFAULT: " + text + ", " + text2);
				}
				Settings.defTracker.Remove(text, text2);
			}
		}

		// Token: 0x0600001B RID: 27 RVA: 0x00004391 File Offset: 0x00002591
		private static void ResetAllToDefaults()
		{
			Dialog_DS_Settings.ResetDSUToDefaults(null);
		}

		// Token: 0x0600001C RID: 28 RVA: 0x0000439C File Offset: 0x0000259C
		public static void ExposeDSUSettings(IEnumerable<ThingDef> units)
		{
			if (units == null)
			{
				Log.Warning("Passed null units");
				return;
			}
			List<ThingDef> list = units.ToList<ThingDef>();
			if (Settings.defTracker == null)
			{
				Log.Error("DefChangeTracker is null");
				return;
			}
			foreach (ThingDef thingDef in list)
			{
				string defName = thingDef.defName;
				Settings.defTracker.ExposeSetting<string>(defName, "label", ref thingDef.label);
				Settings.defTracker.ExposeSetting<int>(defName, "maxNumStacks", ref thingDef.GetCompProperties<Properties>().maxNumberStacks);
				Settings.defTracker.ExposeSetting<float>(defName, "maxTotalMass", ref thingDef.GetCompProperties<Properties>().maxTotalMass);
				Settings.defTracker.ExposeSetting<float>(defName, "maxMassStoredItem", ref thingDef.GetCompProperties<Properties>().maxMassOfStoredItem);
				Settings.defTracker.ExposeSetting<bool>(defName, "showContents", ref thingDef.GetCompProperties<Properties>().showContents);
				Settings.defTracker.ExposeSetting<GuiOverlayType>(defName, "overlayType", ref thingDef.GetCompProperties<Properties>().overlayType);
				BuildingProperties building = thingDef.building;
				if (((building != null) ? building.defaultStorageSettings : null) == null)
				{
					Log.Warning("LWM.DeepStorage found " + thingDef.defName + " has no defaultStorageSettings. This should probably not happen?");
				}
				else
				{
					StoragePriority priority = thingDef.building.defaultStorageSettings.Priority;
					Settings.defTracker.ExposeSetting<StoragePriority>(defName, "storagePriority", ref priority);
					thingDef.building.defaultStorageSettings.Priority = priority;
				}
				BuildingProperties building2 = thingDef.building;
				if (((building2 != null) ? building2.fixedStorageSettings : null) != null)
				{
					Settings.defTracker.ExposeSettingDeep<ThingFilter>(defName, "filter", ref thingDef.building.fixedStorageSettings.filter);
				}
				if (Scribe.mode == 2)
				{
					bool flag = false;
					Scribe_Values.Look<bool>(ref flag, "DSU_" + defName + "_disabled", false, false);
					if (flag)
					{
						Settings.defTracker.AddDefaultValue(defName, "def", thingDef);
						Dialog_DS_Settings.RemoveDefFromUse(thingDef);
					}
				}
				else if (Scribe.mode == 1 && Settings.defTracker.HasDefaultValueFor(defName, "def"))
				{
					bool flag2 = true;
					Scribe_Values.Look<bool>(ref flag2, "DSU_" + defName + "_disabled", false, false);
				}
			}
		}

		// Token: 0x0400001D RID: 29
		private float totalContentHeight = 1000f;

		// Token: 0x0400001E RID: 30
		private Vector2 scrollPosition;

		// Token: 0x0400001F RID: 31
		private const float TopAreaHeight = 40f;

		// Token: 0x04000020 RID: 32
		private const float TopButtonHeight = 35f;

		// Token: 0x04000021 RID: 33
		private const float TopButtonWidth = 150f;

		// Token: 0x04000022 RID: 34
		private const float ScrollBarWidthMargin = 18f;

		// Token: 0x04000023 RID: 35
		private const float LabelHeight = 22f;

		// Token: 0x04000024 RID: 36
		private HashSet<ThingDef> unitsToBeDisabled;

		// Token: 0x04000025 RID: 37
		public DefChangeTracker tracker = Settings.defTracker;

		// Token: 0x02000043 RID: 67
		private class Dialog_DSU_Settings : Window
		{
			// Token: 0x060000FB RID: 251 RVA: 0x0000AC5C File Offset: 0x00008E5C
			public Dialog_DSU_Settings(ThingDef def)
				: base(null)
			{
				this.forcePause = true;
				this.doCloseX = true;
				this.doCloseButton = false;
				this.closeOnClickedOutside = true;
				this.absorbInputAroundWindow = true;
				this.def = def;
				if (this.tracker.HasDefaultValueFor(def.defName, "filter"))
				{
					this.useCustomThingFilter = true;
				}
				this.SetTempVars();
			}

			// Token: 0x060000FC RID: 252 RVA: 0x0000ACF8 File Offset: 0x00008EF8
			private void SetTempVars()
			{
				this.tmpLabel = this.def.label;
				this.tmpMaxNumStacks = this.def.GetCompProperties<Properties>().maxNumberStacks;
				this.tmpMaxTotalMass = this.def.GetCompProperties<Properties>().maxTotalMass;
				this.tmpMaxMassStoredItem = this.def.GetCompProperties<Properties>().maxMassOfStoredItem;
				this.tmpShowContents = this.def.GetCompProperties<Properties>().showContents;
				this.tmpStoragePriority = this.def.building.defaultStorageSettings.Priority;
				this.tmpOverlayType = this.def.GetCompProperties<Properties>().overlayType;
			}

			// Token: 0x060000FD RID: 253 RVA: 0x0000ADA0 File Offset: 0x00008FA0
			private void SetTempVarsToDefaults()
			{
				this.SetTempVars();
				this.tmpLabel = this.tracker.GetDefaultValue<string>(this.def.defName, "label", this.tmpLabel);
				this.tmpMaxNumStacks = this.tracker.GetDefaultValue<int>(this.def.defName, "maxNumStacks", this.tmpMaxNumStacks);
				this.tmpMaxTotalMass = this.tracker.GetDefaultValue<float>(this.def.defName, "maxTotalMass", this.tmpMaxTotalMass);
				this.tmpMaxMassStoredItem = this.tracker.GetDefaultValue<float>(this.def.defName, "maxMassStoredItem", this.tmpMaxMassStoredItem);
				this.tmpShowContents = this.tracker.GetDefaultValue<bool>(this.def.defName, "showContents", this.tmpShowContents);
				this.tmpStoragePriority = this.tracker.GetDefaultValue<StoragePriority>(this.def.defName, "storagePriority", this.tmpStoragePriority);
				this.tmpOverlayType = this.tracker.GetDefaultValue<GuiOverlayType>(this.def.defName, "overlayType", this.tmpOverlayType);
				this.useCustomThingFilter = false;
				this.customThingFilter = null;
			}

			// Token: 0x060000FE RID: 254 RVA: 0x0000AED4 File Offset: 0x000090D4
			private bool AreTempVarsDefaults()
			{
				Properties compProperties = this.def.GetCompProperties<Properties>();
				return !(this.tmpLabel != this.def.label) && this.tmpMaxMassStoredItem == compProperties.maxMassOfStoredItem && this.tmpMaxNumStacks == compProperties.maxNumberStacks && this.tmpMaxTotalMass == compProperties.maxTotalMass && this.tmpOverlayType == compProperties.overlayType && this.tmpShowContents == compProperties.showContents && this.tmpStoragePriority == this.def.building.defaultStorageSettings.Priority && !this.useCustomThingFilter;
			}

			// Token: 0x17000014 RID: 20
			// (get) Token: 0x060000FF RID: 255 RVA: 0x00003A21 File Offset: 0x00001C21
			public override Vector2 InitialSize
			{
				get
				{
					return new Vector2(900f, 700f);
				}
			}

			// Token: 0x06000100 RID: 256 RVA: 0x0000AF7C File Offset: 0x0000917C
			public override void DoWindowContents(Rect inRect)
			{
				Rect rect;
				rect..ctor(inRect.x, inRect.y, inRect.width, inRect.height - Window.CloseButSize.y - 5f);
				this.y += 200f;
				Rect rect2;
				rect2..ctor(0f, 0f, rect.width - 20f, this.y);
				Widgets.BeginScrollView(rect, ref this.DSUScrollPosition, rect2, true);
				Listing_Standard listing_Standard = new Listing_Standard();
				listing_Standard.Begin(rect2);
				try
				{
					listing_Standard.Label(this.def.label, -1f, null);
					listing_Standard.GapLine(12f);
					this.tmpLabel = listing_Standard.TextEntryLabeled(Translator.Translate("LWMDSpDSUlabel"), this.tmpLabel, 1);
					string text = null;
					listing_Standard.TextFieldNumericLabeled<int>(Translator.Translate("LWM_DS_maxNumStacks").CapitalizeFirst() + " " + TranslatorFormattedStringExtensions.Translate("LWM_DS_Default", this.tracker.GetDefaultValue<int>(this.def.defName, "maxNumStacks", this.tmpMaxNumStacks)), ref this.tmpMaxNumStacks, ref text, 0f, 1E+09f);
					text = null;
					listing_Standard.TextFieldNumericLabeled<float>(Translator.Translate("LWM_DS_maxTotalMass").CapitalizeFirst() + " " + TranslatorFormattedStringExtensions.Translate("LWM_DS_Default", this.tracker.GetDefaultValue<float>(this.def.defName, "maxTotalMass", this.tmpMaxTotalMass).ToString()), ref this.tmpMaxTotalMass, ref text, 0f, 1E+09f);
					text = null;
					listing_Standard.TextFieldNumericLabeled<float>(Translator.Translate("LWM_DS_maxMassOfStoredItem").CapitalizeFirst() + " " + TranslatorFormattedStringExtensions.Translate("LWM_DS_Default", this.tracker.GetDefaultValue<float>(this.def.defName, "maxMassStoredItem", this.tmpMaxMassStoredItem).ToString()), ref this.tmpMaxMassStoredItem, ref text, 0f, 1E+09f);
					listing_Standard.CheckboxLabeled(Translator.Translate("LWMDSpDSUshowContents"), ref this.tmpShowContents, null, 0f, 1f);
					listing_Standard.GapLine(12f);
					listing_Standard.EnumRadioButton<GuiOverlayType>(ref this.tmpOverlayType, Translator.Translate("LWMDSpDSUoverlay"), "", true, null);
					listing_Standard.GapLine(12f);
					listing_Standard.EnumRadioButton<StoragePriority>(ref this.tmpStoragePriority, Translator.Translate("LWMDSpDSUstoragePriority"), "", true, null);
					listing_Standard.GapLine(12f);
					listing_Standard.CheckboxLabeled(Translator.Translate("LWMDSpDSUchangeFilterQ"), ref this.useCustomThingFilter, Translator.Translate("LWMDSpDSUchangeFilterQDesc"), 0f, 1f);
					this.y = listing_Standard.CurHeight;
				}
				catch (Exception ex)
				{
					Listing_Standard listing_Standard2 = listing_Standard;
					string text2 = "ERROR: Failed to load ";
					string defName = this.def.defName;
					string text3 = ": ";
					Exception ex2 = ex;
					listing_Standard2.Label(text2 + defName + text3 + ((ex2 != null) ? ex2.ToString() : null), -1f, null);
				}
				listing_Standard.End();
				try
				{
					if (this.useCustomThingFilter)
					{
						if (this.customThingFilter == null)
						{
							this.customThingFilter = new ThingFilter();
							this.customThingFilter.CopyAllowancesFrom(this.def.building.fixedStorageSettings.filter);
						}
						Rect rect3 = new Rect(20f, this.y, (rect2.width - 40f) * 3f / 4f, 400f);
						this.y += 400f;
						ThingFilterUI.DoThingFilterConfigWindow(rect3, this.thingFilterState, this.customThingFilter, null, 1, null, null, false, false, false, null, null);
					}
					else if (this.customThingFilter != null || this.tracker.HasDefaultValueFor(this.def.defName, "filter"))
					{
						this.customThingFilter = null;
						if (this.tracker.HasDefaultValueFor(this.def.defName, "filter"))
						{
							this.def.building.fixedStorageSettings.filter = this.tracker.GetDefaultValue<ThingFilter>(this.def.defName, "filter", null);
							this.tracker.Remove(this.def.defName, "filter");
						}
					}
				}
				catch (Exception ex3)
				{
					string text4 = "LWM.DeepStorage: using custom filter failed with error: ";
					Exception ex4 = ex3;
					Log.Warning(text4 + ((ex4 != null) ? ex4.ToString() : null));
					Widgets.Label(new Rect(20f, this.y, rect2.width - 40f, 22f), "COULD NOT HANDLE CUSTOM FILTER");
					this.y += 22f;
				}
				Widgets.EndScrollView();
				Rect rect4;
				rect4..ctor(inRect.width - Window.CloseButSize.x, inRect.height - Window.CloseButSize.y, Window.CloseButSize.x, Window.CloseButSize.y);
				if (Widgets.ButtonText(rect4, Translator.Translate("CancelButton"), true, true, true, null))
				{
					this.Close(true);
				}
				rect4..ctor(inRect.width - (2f * Window.CloseButSize.x + 5f), inRect.height - Window.CloseButSize.y, Window.CloseButSize.x, Window.CloseButSize.y);
				if (Widgets.ButtonText(rect4, Translator.Translate("AcceptButton"), true, true, true, null))
				{
					Properties compProperties = this.def.GetCompProperties<Properties>();
					GUI.FocusControl(null);
					this.tracker.UpdateToNewValue<string>(this.def.defName, "label", this.tmpLabel, ref this.def.label);
					this.tracker.UpdateToNewValue<int>(this.def.defName, "maxNumStacks", this.tmpMaxNumStacks, ref compProperties.maxNumberStacks);
					this.def.building.maxItemsInCell = this.tmpMaxNumStacks;
					this.tracker.UpdateToNewValue<float>(this.def.defName, "maxTotalMass", this.tmpMaxTotalMass, ref compProperties.maxTotalMass);
					this.tracker.UpdateToNewValue<float>(this.def.defName, "maxMassStoredItem", this.tmpMaxMassStoredItem, ref compProperties.maxMassOfStoredItem);
					this.tracker.UpdateToNewValue<bool>(this.def.defName, "showContents", this.tmpShowContents, ref compProperties.showContents);
					this.tracker.UpdateToNewValue<GuiOverlayType>(this.def.defName, "overlayType", this.tmpOverlayType, ref compProperties.overlayType);
					StoragePriority priority = this.def.building.defaultStorageSettings.Priority;
					this.tracker.UpdateToNewValue<StoragePriority>(this.def.defName, "storagePriority", this.tmpStoragePriority, ref priority);
					this.def.building.defaultStorageSettings.Priority = priority;
					if (this.useCustomThingFilter)
					{
						if (!this.tracker.HasDefaultValueFor(this.def.defName, "filter"))
						{
							this.tracker.AddDefaultValue(this.def.defName, "filter", this.def.building.fixedStorageSettings.filter);
						}
						this.def.building.fixedStorageSettings.filter = this.customThingFilter;
					}
					else if (this.tracker.HasDefaultValueFor(this.def.defName, "filter"))
					{
						this.def.building.fixedStorageSettings.filter = this.tracker.GetDefaultValue<ThingFilter>(this.def.defName, "filter", null);
						this.tracker.Remove(this.def.defName, "filter");
					}
					if (Find.Maps != null)
					{
						foreach (Map map in Find.Maps)
						{
							map.GetComponent<MapComponentDS>().DirtyEntireCache();
						}
					}
					this.Close(true);
				}
				rect4..ctor(inRect.width - (4f * Window.CloseButSize.x + 10f), inRect.height - Window.CloseButSize.y, 2f * Window.CloseButSize.x, Window.CloseButSize.y);
				if (!this.AreTempVarsDefaults() && Widgets.ButtonText(rect4, Translator.Translate("ResetBinding"), true, true, true, null))
				{
					this.SetTempVarsToDefaults();
				}
			}

			// Token: 0x06000101 RID: 257 RVA: 0x0000B8B0 File Offset: 0x00009AB0
			public override void PreOpen()
			{
				base.PreOpen();
				this.thingFilterState.quickSearch.Reset();
			}

			// Token: 0x04000093 RID: 147
			private DefChangeTracker tracker = Settings.defTracker;

			// Token: 0x04000094 RID: 148
			private ThingDef def;

			// Token: 0x04000095 RID: 149
			private string tmpLabel;

			// Token: 0x04000096 RID: 150
			private int tmpMaxNumStacks;

			// Token: 0x04000097 RID: 151
			private float tmpMaxTotalMass;

			// Token: 0x04000098 RID: 152
			private float tmpMaxMassStoredItem;

			// Token: 0x04000099 RID: 153
			private bool tmpShowContents;

			// Token: 0x0400009A RID: 154
			private GuiOverlayType tmpOverlayType;

			// Token: 0x0400009B RID: 155
			private StoragePriority tmpStoragePriority;

			// Token: 0x0400009C RID: 156
			private bool useCustomThingFilter;

			// Token: 0x0400009D RID: 157
			private ThingFilter customThingFilter;

			// Token: 0x0400009E RID: 158
			private ThingFilterUI.UIState thingFilterState = new ThingFilterUI.UIState();

			// Token: 0x0400009F RID: 159
			private Vector2 DSUScrollPosition = new Vector2(0f, 0f);

			// Token: 0x040000A0 RID: 160
			private float y = 1000f;

			// Token: 0x040000A1 RID: 161
			private const float CustomThingFilterHeight = 400f;
		}
	}
}
