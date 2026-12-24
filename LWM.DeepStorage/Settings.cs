using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using RimWorld;
using UnityEngine;
using Verse;

namespace LWM.DeepStorage
{
	// Token: 0x02000004 RID: 4
	public class Settings : ModSettings
	{
		// Token: 0x17000001 RID: 1
		// (get) Token: 0x06000005 RID: 5 RVA: 0x000020F5 File Offset: 0x000002F5
		public static IEnumerable<ThingDef> AllDeepStorageUnits
		{
			get
			{
				return new Settings.<get_AllDeepStorageUnits>d__24(-2);
			}
		}

		// Token: 0x17000002 RID: 2
		// (get) Token: 0x06000006 RID: 6 RVA: 0x000020FE File Offset: 0x000002FE
		public static IEnumerable<ThingDef> LoadedDeepStorageUnits
		{
			get
			{
				return new Settings.<get_LoadedDeepStorageUnits>d__26(-2);
			}
		}

		// Token: 0x17000003 RID: 3
		// (get) Token: 0x06000007 RID: 7 RVA: 0x00002107 File Offset: 0x00000307
		public static IEnumerable<ThingDef> StoredDeepStorageUnits
		{
			get
			{
				return new Settings.<get_StoredDeepStorageUnits>d__28(-2);
			}
		}

		// Token: 0x06000008 RID: 8 RVA: 0x00002110 File Offset: 0x00000310
		public static ThingDef FindDeepStorageDef(string defName)
		{
			foreach (ThingDef thingDef in Settings.AllDeepStorageUnits)
			{
				if (thingDef.defName == defName)
				{
					return thingDef;
				}
			}
			return null;
		}

		// Token: 0x06000009 RID: 9 RVA: 0x0000216C File Offset: 0x0000036C
		public static void MakeAllStorageDeepStorage()
		{
			List<string> list = new List<string>();
			foreach (ThingDef thingDef in DefDatabase<ThingDef>.AllDefsListForReading)
			{
				if (thingDef.thingClass != null && typeof(Building_Storage).IsAssignableFrom(thingDef.thingClass))
				{
					ModContentPack modContentPack = thingDef.modContentPack;
					if (((modContentPack != null) ? modContentPack.PackageId : null) != "spdskatr.projectrimfactory")
					{
						try
						{
							if (!thingDef.HasAssignableCompFrom(typeof(CompDeepStorage)))
							{
								list.Add(thingDef.defName);
								Properties properties = new Properties();
								properties.maxNumberStacks = thingDef.building.maxItemsInCell;
								if (properties.maxNumberStacks == 1)
								{
									properties.timeStoringTakes = 0;
								}
								else
								{
									properties.timeStoringTakes = 10;
									properties.additionalTimeEachStack = 45;
									properties.minTimeStoringTakes = 10;
								}
								properties.overlayType = GuiOverlayType.SumOfItemsPerCell;
								thingDef.comps.Add(properties);
							}
							if (thingDef.inspectorTabs == null)
							{
								thingDef.inspectorTabs = new List<Type>();
							}
							if (!thingDef.inspectorTabs.Contains(typeof(ITab_DeepStorage_Inventory)))
							{
								thingDef.inspectorTabs.Add(typeof(ITab_DeepStorage_Inventory));
								if (thingDef.inspectorTabsResolved == null)
								{
									thingDef.inspectorTabsResolved = new List<InspectTabBase>();
								}
								thingDef.inspectorTabsResolved.Add(InspectTabManager.GetSharedInstance(typeof(ITab_DeepStorage_Inventory)));
							}
							thingDef.drawGUIOverlay = true;
							thingDef.drawGUIOverlayQuality = false;
						}
						catch (Exception ex)
						{
							string text = "LWM.DeepStorage: Tried to make ";
							string defName = thingDef.defName;
							string text2 = " into a Deep Storage item, but failed: ";
							Exception ex2 = ex;
							Log.Error(text + defName + text2 + ((ex2 != null) ? ex2.ToString() : null));
						}
					}
				}
			}
			if (list.Count > 0)
			{
				Log.Message("LWM.DeepStorage: Making " + string.Join(", ", list) + " into Deep Storage");
			}
		}

		// Token: 0x0600000A RID: 10 RVA: 0x00002378 File Offset: 0x00000578
		public static void DoSettingsWindowContents(Rect inRect)
		{
			Color color = GUI.color;
			Rect rect = GenUI.ContractedBy(inRect, 10f);
			Widgets.DrawHighlight(rect);
			bool flag = Settings.totalContentHeight > rect.height;
			Rect rect2;
			rect2..ctor(0f, 0f, rect.width - (flag ? 18f : 0f), Settings.totalContentHeight);
			Widgets.BeginScrollView(rect, ref Settings.scrollPosition, rect2, true);
			Listing_Standard listing_Standard = new Listing_Standard(2);
			listing_Standard.Begin(new Rect(0f, 0f, rect2.width, 9999f));
			ThingDef named = DefDatabase<ThingDef>.GetNamed("Shelf", false);
			if (named != null && Settings.defTracker.HasDefaultValueFor("shelf", "cost"))
			{
				listing_Standard.Label(Translator.Translate("LWMDSVanillaShelves"), -1f, Translator.Translate("LWMDSVanillaShelvesDesc"));
				Text.Font = 1;
				int costStuffCount = named.costStuffCount;
				string text = costStuffCount.ToString();
				listing_Standard.TextFieldNumericLabeled<int>(Translator.Translate("LWMDSVanillaShelvesCost"), ref costStuffCount, ref text, 0f, 1E+09f);
				if (costStuffCount != named.costStuffCount)
				{
					Settings.defTracker.AddDefaultValue("shelf", "cost", costStuffCount);
					named.costStuffCount = costStuffCount;
					ThingDef named2 = DefDatabase<ThingDef>.GetNamed("ShelfSmall", false);
					if (named2 != null)
					{
						named2.costStuffCount = costStuffCount / 2;
					}
				}
				Text.Font = 2;
				listing_Standard.GapLine(12f);
			}
			listing_Standard.CheckboxLabeled(Translator.Translate("LWMDSmakeAllStorageDeepStorage"), ref Settings.makeAllStorageDeepStorage, Translator.Translate("LWMDSmakeAllStorageDeepStorageDesc"), 0f, 1f);
			listing_Standard.GapLine(12f);
			listing_Standard.Label(Translator.Translate("LWMDShaulToStorageExplanation"), -1f, null);
			listing_Standard.CheckboxLabeled(Translator.Translate("LWMDSrobotsCanUse"), ref Settings.robotsCanUse, Translator.Translate("LWMDSrobotsCanUseDesc"), 0f, 1f);
			string[] array = new string[]
			{
				Translator.Translate("LWM_DS_Int_Animal"),
				Translator.Translate("LWM_DS_Int_ToolUser"),
				Translator.Translate("LWM_DS_Int_Humanlike")
			};
			listing_Standard.EnumRadioButton<Intelligence>(ref Patch_IsGoodStoreCell.NecessaryIntelligenceToUseDeepStorage, Translator.Translate("LWM_DS_IntTitle"), Translator.Translate("LWM_DS_IntDesc"), false, array);
			listing_Standard.GapLine(12f);
			listing_Standard.Label(Translator.Translate("LWMDSstoringDelaySettings"), -1f, null);
			listing_Standard.Label(Translator.Translate("LWMDSstoringDelayExplanation"), -1f, null);
			listing_Standard.CheckboxLabeled(Translator.Translate("LWMDSstoringTakesTimeLabel"), ref Settings.storingTakesTime, Translator.Translate("LWMDSstoringTakesTimeDesc"), 0f, 1f);
			listing_Standard.Label(TranslatorFormattedStringExtensions.Translate("LWMDSstoringGlobalScale", (Settings.storingGlobalScale * 100f).ToString("0.")), -1f, null);
			Settings.storingGlobalScale = listing_Standard.Slider(Settings.storingGlobalScale, 0f, 2f);
			listing_Standard.CheckboxLabeled(Translator.Translate("LWMDSstoringTimeConsidersStackSize"), ref Settings.storingTimeConsidersStackSize, Translator.Translate("LWMDSstoringTimeConsidersStackSizeDesc"), 0f, 1f);
			if (listing_Standard.ButtonText(Translator.Translate("LWMDSstoringDelaySettings") + ": " + Translator.Translate("ResetBinding"), null, 1f))
			{
				Settings.storingTakesTime = true;
				Settings.storingGlobalScale = 1f;
				Settings.storingTimeConsidersStackSize = true;
			}
			listing_Standard.GapLine(12f);
			listing_Standard.CheckboxLabeled(Translator.Translate("LWMDSdisableMassLimits"), ref Settings.disableMassLimits, Translator.Translate("LWMDSdisableMassLimitsDesc"), 0f, 1f);
			listing_Standard.GapLine(12f);
			if (listing_Standard.ButtonTextLabeled(Translator.Translate("LWM_DS_defaultStoragePriority"), StoragePriorityHelper.Label(Settings.defaultStoragePriority), 0, null, null))
			{
				List<FloatMenuOption> list = new List<FloatMenuOption>();
				using (IEnumerator enumerator = Enum.GetValues(typeof(StoragePriority)).GetEnumerator())
				{
					while (enumerator.MoveNext())
					{
						StoragePriority p = (StoragePriority)enumerator.Current;
						list.Add(new FloatMenuOption(StoragePriorityHelper.Label(p), delegate
						{
							Settings.defaultStoragePriority = p;
							foreach (ThingDef thingDef in Settings.AllDeepStorageUnits)
							{
								thingDef.building.defaultStorageSettings.Priority = p;
							}
						}, 4, null, null, 0f, null, null, true, 0));
					}
				}
				Find.WindowStack.Add(new FloatMenu(list));
			}
			listing_Standard.GapLine(12f);
			listing_Standard.Label(Translator.Translate("LWM_DS_userInterface"), -1f, null);
			listing_Standard.CheckboxLabeled(Translator.Translate("LWM_DS_useEjectButton"), ref Settings.useEjectButton, Translator.Translate("LWM_DS_useEjectButtonDesc"), 0f, 1f);
			listing_Standard.Label(Translator.Translate("LWM_DS_VanillaHasContentsInBrackets"), -1f, null);
			bool flag2 = Patch_Building_Storage_Gizmos.cutoffBuildingStorageGizmos < 0;
			listing_Standard.CheckboxLabeled("    " + Translator.Translate("LWM_DS_UseVanillaContentsInBrackets"), ref flag2, Translator.Translate("LWM_DS_UseVanillaContentsInBracketsDesc"), 0f, 1f);
			if (flag2)
			{
				Patch_Building_Storage_Gizmos.cutoffBuildingStorageGizmos = -1;
			}
			else
			{
				if (Patch_Building_Storage_Gizmos.cutoffBuildingStorageGizmos < 0)
				{
					Patch_Building_Storage_Gizmos.cutoffBuildingStorageGizmos = 12;
				}
				bool flag3 = Patch_Building_Storage_Gizmos.cutoffBuildingStorageGizmos > 0;
				listing_Standard.CheckboxLabeled("    " + Translator.Translate("LWM_DS_showContentsInBrackets"), ref flag3, Translator.Translate("LWM_DS_showContentsInBracketsDesc"), 0f, 1f);
				if (flag3)
				{
					if (Patch_Building_Storage_Gizmos.cutoffBuildingStorageGizmos == 0)
					{
						Patch_Building_Storage_Gizmos.cutoffBuildingStorageGizmos = 12;
					}
					string text2 = Patch_Building_Storage_Gizmos.cutoffBuildingStorageGizmos.ToString();
					listing_Standard.TextFieldNumericLabeled<int>("    " + Translator.Translate("LWM_DS_howManyContentsInBrackets"), ref Patch_Building_Storage_Gizmos.cutoffBuildingStorageGizmos, ref text2, 1f, 1E+09f);
				}
				else
				{
					Patch_Building_Storage_Gizmos.cutoffBuildingStorageGizmos = 0;
				}
			}
			ModMetaData modMetaData;
			if ((modMetaData = ModLister.GetActiveModWithIdentifier("netrve.dsgui", false)) != null)
			{
				GUI.color = Color.gray;
				listing_Standard.Label(TranslatorFormattedStringExtensions.Translate("LWMDSignoredDueTo", modMetaData.Name), -1f, null);
			}
			listing_Standard.CheckboxLabeled(Translator.Translate("LWM_DS_useDSRightClick"), ref Settings.useDeepStorageRightClickLogic, Translator.Translate("LWM_DS_useDSRightClickDesc"), 0f, 1f);
			listing_Standard.GapLine(12f);
			GUI.color = color;
			Listing_Standard listing_Standard2 = listing_Standard;
			string text3 = Translator.Translate("LWM_DS_Storage_ArchitectMenuSettings");
			DesignationCategoryDef named3 = DefDatabase<DesignationCategoryDef>.GetNamed(Settings.architectMenuDesigCatDef, true);
			if (listing_Standard2.ButtonTextLabeled(text3, (named3 != null) ? named3.LabelCap : "--ERROR--", 0, null, null))
			{
				List<FloatMenuOption> list2 = new List<FloatMenuOption>();
				List<DesignationCategoryDef> allDefsListForReading = DefDatabase<DesignationCategoryDef>.AllDefsListForReading;
				list2.Add(new FloatMenuOption(Settings.architectMenuActualDef.LabelCap + " (" + Translator.Translate("default") + " - " + Settings.architectMenuActualDef.defName + ")", delegate
				{
					Settings.ArchitectMenu_ChangeLocation("LWM_DS_Storage", false);
				}, 4, null, null, 0f, null, null, true, 0));
				list2.Add(new FloatMenuOption(DefDatabase<DesignationCategoryDef>.GetNamed("Furniture", true).LabelCap + " (Furniture)", delegate
				{
					Settings.ArchitectMenu_ChangeLocation("Furniture", false);
				}, 4, null, null, 0f, null, null, true, 0));
				using (List<DesignationCategoryDef>.Enumerator enumerator2 = allDefsListForReading.GetEnumerator())
				{
					while (enumerator2.MoveNext())
					{
						DesignationCategoryDef adcd = enumerator2.Current;
						if (adcd.defName != "LWM_DS_Storage" && adcd.defName != "Furniture")
						{
							list2.Add(new FloatMenuOption(adcd.LabelCap + " (" + adcd.defName + ")", delegate
							{
								Settings.ArchitectMenu_ChangeLocation(adcd.defName, false);
							}, 4, null, null, 0f, null, null, true, 0));
						}
					}
				}
				Find.WindowStack.Add(new FloatMenu(list2));
			}
			listing_Standard.CheckboxLabeled(Translator.Translate("LWM_DS_Storage_ArchitectMenuAlwaysShowCategory"), ref Settings.architectMenuAlwaysShowCategory, Translator.Translate("LWM_DS_Storage_ArchitectMenuAlwaysShowDesc"), 0f, 1f);
			if (Settings.architectMenuAlwaysShowCategory != Settings.architectMenuAlwaysShowTmp)
			{
				if (Settings.architectMenuAlwaysShowCategory)
				{
					Settings.ArchitectMenu_Show();
				}
				else if (Settings.architectMenuDesigCatDef != "LWM_DS_Storage")
				{
					Settings.ArchitectMenu_Hide();
				}
				Settings.architectMenuAlwaysShowTmp = Settings.architectMenuAlwaysShowCategory;
			}
			listing_Standard.CheckboxLabeled(Translator.Translate("LWM_DS_Storage_ArchitectMenuMoveALL"), ref Settings.architectMenuMoveALLStorageItems, Translator.Translate("LWM_DS_Storage_ArchitectMenuMoveALLDesc"), 0f, 1f);
			if (Settings.architectMenuMoveALLStorageItems != Settings.architectMenuMoveALLTmp)
			{
				string text4 = Settings.architectMenuDesigCatDef;
				if (!Settings.architectMenuMoveALLStorageItems)
				{
					Settings.architectMenuMoveALLStorageItems = true;
					Settings.ArchitectMenu_ChangeLocation("Furniture", false);
					Settings.architectMenuMoveALLStorageItems = false;
				}
				Settings.ArchitectMenu_ChangeLocation(text4, false);
				Settings.architectMenuMoveALLTmp = Settings.architectMenuMoveALLStorageItems;
			}
			listing_Standard.GapLine(12f);
			ModMetaData modMetaData2;
			if ((modMetaData2 = ModLister.GetActiveModWithIdentifier("spdskatr.projectrimfactory", false)) == null)
			{
				modMetaData2 = ModLister.GetActiveModWithIdentifier("zymex.prf.lite", false) ?? ModLister.GetActiveModWithIdentifier("Skullywag.ExtendedStorage", false);
			}
			modMetaData = modMetaData2;
			if (modMetaData != null)
			{
				GUI.color = Color.gray;
				listing_Standard.Label(TranslatorFormattedStringExtensions.Translate("LWMDSignoredDueTo", modMetaData.Name), -1f, null);
			}
			listing_Standard.CheckboxLabeled(Translator.Translate("LWMDSoverCapacityCheck"), ref Settings.checkOverCapacity, Translator.Translate("LWMDSoverCapacityCheckDesc"), 0f, 1f);
			GUI.color = color;
			listing_Standard.GapLine(12f);
			listing_Standard.CheckboxLabeled(Translator.Translate("LWMDSuseOldBoringStackingGraphic"), ref Settings.useBoringOldStackingGraphic, Translator.Translate("LWMDSuseOldBoringStackingGraphicDesc"), 0f, 1f);
			listing_Standard.GapLine(12f);
			if (Settings.allowPerDSUSettings)
			{
				if (listing_Standard.ButtonText(Translator.Translate("LWMDSperDSUSettings"), null, 1f))
				{
					Find.WindowStack.Add(new Dialog_DS_Settings());
				}
			}
			else
			{
				listing_Standard.CheckboxLabeled(Translator.Translate("LWMDSperDSUturnOn"), ref Settings.allowPerDSUSettings, Translator.Translate("LWMDSperDSUturnOnDesc"), 0f, 1f);
			}
			listing_Standard.GapLine(12f);
			listing_Standard.CheckboxLabeled(Translator.Translate("LWMDSListerHaulablesTick"), ref Settings.listerHaulablesPerformanceBoost, Translator.Translate("LWMDSListerHaulablesTickDesc"), 0f, 1f);
			listing_Standard.GapLine(12f);
			Settings.totalContentHeight = listing_Standard.CurHeight + 10f;
			listing_Standard.End();
			Widgets.EndScrollView();
		}

		// Token: 0x0600000B RID: 11 RVA: 0x00002EF4 File Offset: 0x000010F4
		public static void DefsLoaded()
		{
			if (Settings.makeAllStorageDeepStorage)
			{
				Settings.MakeAllStorageDeepStorage();
			}
			ThingDef named = DefDatabase<ThingDef>.GetNamed("Shelf", false);
			if (named != null)
			{
				named.costStuffCount = 60;
				ThingDef named2 = DefDatabase<ThingDef>.GetNamed("ShelfSmall", false);
				if (named2 != null)
				{
					named2.costStuffCount = 30;
				}
				Settings.defTracker.AddDefaultValue("shelf", "cost", 60);
			}
			if (Settings.defaultStoragePriority != 4)
			{
				foreach (ThingDef thingDef in Settings.AllDeepStorageUnits)
				{
					BuildingProperties building = thingDef.building;
					if (((building != null) ? building.defaultStorageSettings : null) != null)
					{
						thingDef.building.defaultStorageSettings.Priority = Settings.defaultStoragePriority;
					}
					else
					{
						Log.Warning("LWM.DeepStorage could not set priority for " + thingDef.defName);
					}
				}
			}
			if (Settings.disableMassLimits)
			{
				foreach (ThingDef thingDef2 in Settings.AllDeepStorageUnits)
				{
					List<CompProperties> comps = thingDef2.comps;
					Properties properties = ((comps != null) ? comps.OfType<Properties>().FirstOrDefault<Properties>() : null);
					if (properties != null)
					{
						properties.maxTotalMass = -1f;
					}
				}
			}
			LoadedModManager.ReadModSettings<Settings>(LoadedModManager.GetMod(typeof(DeepStorageMod)).Content.FolderName, "DeepStorageMod");
			foreach (ThingDef thingDef3 in Settings.AllDeepStorageUnits)
			{
				int maxNumberStacks = thingDef3.GetCompProperties<Properties>().maxNumberStacks;
				if (thingDef3.building.maxItemsInCell > maxNumberStacks)
				{
					Log.Message(string.Concat(new string[]
					{
						"LWM.DeepStorage: Overriding ",
						thingDef3.defName,
						"'s number of stacks (",
						thingDef3.building.maxItemsInCell.ToString(),
						") to LOWER number from mod settings: ",
						maxNumberStacks.ToString(),
						" (but you're the boss!)"
					}));
				}
				thingDef3.building.maxItemsInCell = maxNumberStacks;
			}
			if (Settings.architectMenuActualDef == null)
			{
				Settings.architectMenuActualDef = DefDatabase<DesignationCategoryDef>.GetNamed("LWM_DS_Storage", true);
			}
			if (Settings.architectMenuDesigCatDef != "LWM_DS_Storage" || Settings.architectMenuMoveALLStorageItems)
			{
				Settings.ArchitectMenu_ChangeLocation(Settings.architectMenuDesigCatDef, true);
			}
		}

		// Token: 0x0600000C RID: 12 RVA: 0x00003158 File Offset: 0x00001358
		public static void ArchitectMenu_ChangeLocation(string newDefName, bool loadingOnStartup = false)
		{
			if (loadingOnStartup)
			{
				DefDatabase<DesignationCategoryDef>.GetNamed("LWM_DS_Storage", true);
			}
			else
			{
				DefDatabase<DesignationCategoryDef>.GetNamed(Settings.architectMenuDesigCatDef, false);
			}
			if (newDefName == "LWM_DS_Storage")
			{
				Settings.ArchitectMenu_Show();
			}
			if (Settings.architectMenuMoveALLStorageItems && !Settings.architectMenuAlwaysShowCategory && newDefName == "LWM_DS_Storage" && ModLister.GetActiveModWithIdentifier("Cheetah.QuantumStorageRedux", false) != null)
			{
				newDefName = "QSRStorage";
			}
			DesignationCategoryDef designationCategoryDef = DefDatabase<DesignationCategoryDef>.GetNamed(newDefName, true);
			if (designationCategoryDef == null)
			{
				Log.Warning("LWM.DeepStorage: Failed to find menu category " + newDefName + " - reverting to default");
				newDefName = "LWM_DS_Storage";
				Settings.ArchitectMenu_Show();
				designationCategoryDef = DefDatabase<DesignationCategoryDef>.GetNamed(newDefName, true);
			}
			List<ThingDef> list = Settings.LoadedDeepStorageUnits.ToList<ThingDef>();
			List<DesignationCategoryDef> desigsToNotMove = new List<DesignationCategoryDef>();
			List<DesignationCategoryDef> list2 = new List<DesignationCategoryDef>();
			if (Settings.architectMenuMoveALLStorageItems)
			{
				desigsToNotMove.Add(DefDatabase<DesignationCategoryDef>.GetNamed("Production", true));
				DesignationCategoryDef designationCategoryDef2 = DefDatabase<DesignationCategoryDef>.GetNamed("Replimat_Replimat", false);
				if (designationCategoryDef2 != null)
				{
					desigsToNotMove.Add(designationCategoryDef2);
				}
				designationCategoryDef2 = DefDatabase<DesignationCategoryDef>.GetNamed("VCHE_PipeNetworks", false);
				if (designationCategoryDef2 != null)
				{
					desigsToNotMove.Add(designationCategoryDef2);
				}
				DesignationCategoryDef designationCategoryDef3 = DefDatabase<DesignationCategoryDef>.GetNamed("Industrial", false);
				if (designationCategoryDef3 != null)
				{
					list2.Add(designationCategoryDef3);
				}
				designationCategoryDef3 = DefDatabase<DesignationCategoryDef>.GetNamed("DZ_Industrial", false);
				if (designationCategoryDef3 != null)
				{
					list2.Add(designationCategoryDef3);
				}
				list = DefDatabase<ThingDef>.AllDefsListForReading.FindAll((ThingDef x) => ((x != null) ? x.thingClass : null) != null && (x.thingClass == typeof(Building_Storage) || x.thingClass.IsSubclassOf(typeof(Building_Storage))) && x.designationCategory != null && !desigsToNotMove.Contains(x.designationCategory));
			}
			FieldInfo field = typeof(DesignationCategoryDef).GetField("resolvedDesignators", BindingFlags.Instance | BindingFlags.NonPublic);
			using (List<ThingDef>.Enumerator enumerator = list.GetEnumerator())
			{
				while (enumerator.MoveNext())
				{
					ThingDef d = enumerator.Current;
					if (d.designationCategory != null)
					{
						List<Designator> list3 = (List<Designator>)field.GetValue(d.designationCategory);
						if (d.designatorDropdown == null)
						{
							if (!list2.Contains(d.designationCategory))
							{
								list3.RemoveAll((Designator x) => x is Designator_Build && ((Designator_Build)x).PlacingDef == d);
							}
							list3 = (List<Designator>)field.GetValue(designationCategoryDef);
							list3.RemoveAll((Designator x) => x is Designator_Build && ((Designator_Build)x).PlacingDef == d);
							list3.Add(new Designator_Build(d));
						}
						else
						{
							Predicate<Designator> <>9__4;
							Designator_Dropdown designator_Dropdown = (Designator_Dropdown)list3.Find(delegate(Designator x)
							{
								if (x is Designator_Dropdown)
								{
									List<Designator> elements = ((Designator_Dropdown)x).Elements;
									Predicate<Designator> predicate;
									if ((predicate = <>9__4) == null)
									{
										predicate = (<>9__4 = (Designator y) => y is Designator_Build && ((Designator_Build)y).PlacingDef == d);
									}
									return elements.Find(predicate) != null;
								}
								return false;
							});
							if (designator_Dropdown != null)
							{
								if (!list2.Contains(d.designationCategory))
								{
									list3.Remove(designator_Dropdown);
								}
								list3 = (List<Designator>)field.GetValue(designationCategoryDef);
								if (!list3.Contains(designator_Dropdown))
								{
									list3.Add(designator_Dropdown);
								}
							}
						}
						d.designationCategory = designationCategoryDef;
					}
				}
			}
			if (!Settings.architectMenuAlwaysShowCategory && newDefName != "LWM_DS_Storage")
			{
				Settings.ArchitectMenu_Hide();
			}
			else
			{
				Settings.ArchitectMenu_ClearCache();
			}
			Settings.architectMenuDesigCatDef = newDefName;
			DesignationCategoryDef named;
			if (ModLister.HasActiveModWithName("Extended Storage") && (named = DefDatabase<DesignationCategoryDef>.GetNamed("FurnitureStorage", false)) != null && !Settings.architectMenuAlwaysShowCategory && Settings.architectMenuDesigCatDef != "FurnitureStorage")
			{
				typeof(DefDatabase).MakeGenericType(new Type[] { typeof(DesignationCategoryDef) }).GetMethod("Remove", BindingFlags.Static | BindingFlags.NonPublic).Invoke(null, new object[] { named });
			}
		}

		// Token: 0x0600000D RID: 13 RVA: 0x000034D4 File Offset: 0x000016D4
		public static void ArchitectMenu_Hide()
		{
			DesignationCategoryDef named;
			if ((named = DefDatabase<DesignationCategoryDef>.GetNamed("LWM_DS_Storage", false)) != null && !Settings.architectMenuAlwaysShowCategory)
			{
				typeof(DefDatabase).MakeGenericType(new Type[] { typeof(DesignationCategoryDef) }).GetMethod("Remove", BindingFlags.Static | BindingFlags.NonPublic).Invoke(null, new object[] { named });
			}
			Settings.ArchitectMenu_ClearCache();
		}

		// Token: 0x0600000E RID: 14 RVA: 0x0000353B File Offset: 0x0000173B
		public static void ArchitectMenu_Show()
		{
			if (DefDatabase<DesignationCategoryDef>.GetNamed("LWM_DS_Storage", false) == null)
			{
				DefDatabase<DesignationCategoryDef>.Add(Settings.architectMenuActualDef);
			}
			Settings.ArchitectMenu_ClearCache();
		}

		// Token: 0x0600000F RID: 15 RVA: 0x00003559 File Offset: 0x00001759
		public static void ArchitectMenu_ClearCache()
		{
			typeof(MainTabWindow_Architect).GetMethod("CacheDesPanels", BindingFlags.Instance | BindingFlags.NonPublic).Invoke((MainTabWindow_Architect)MainButtonDefOf.Architect.TabWindow, null);
		}

		// Token: 0x06000010 RID: 16 RVA: 0x00003588 File Offset: 0x00001788
		public override void ExposeData()
		{
			base.ExposeData();
			Scribe_Values.Look<bool>(ref Settings.makeAllStorageDeepStorage, "makeAllStorageDeepStorage", true, false);
			if (Settings.defTracker.HasDefaultValueFor("shelf", "cost"))
			{
				int defaultValue = Settings.defTracker.GetDefaultValue<int>("shelf", "cost", 60);
				Scribe_Values.Look<int>(ref defaultValue, "shelfCost", 60, false);
				if (Scribe.mode == 2)
				{
					Settings.defTracker.AddDefaultValue("shelf", "cost", defaultValue);
					ThingDef thingDef = DefDatabase<ThingDef>.GetNamed("Shelf", false);
					if (thingDef != null)
					{
						thingDef.costStuffCount = defaultValue;
					}
					thingDef = DefDatabase<ThingDef>.GetNamed("ShelfSmall", false);
					if (thingDef != null)
					{
						thingDef.costStuffCount = defaultValue / 2;
					}
				}
			}
			Scribe_Values.Look<bool>(ref Settings.storingTakesTime, "storing_takes_time", true, false);
			Scribe_Values.Look<bool>(ref Settings.disableMassLimits, "disable_mass_limits", false, false);
			Scribe_Values.Look<float>(ref Settings.storingGlobalScale, "storing_global_scale", 1f, false);
			Scribe_Values.Look<bool>(ref Settings.storingTimeConsidersStackSize, "storing_time_CSS", true, false);
			Scribe_Values.Look<bool>(ref Settings.robotsCanUse, "robotsCanUse", true, false);
			Scribe_Values.Look<Intelligence>(ref Patch_IsGoodStoreCell.NecessaryIntelligenceToUseDeepStorage, "int_to_use_DS", 1, false);
			Scribe_Values.Look<StoragePriority>(ref Settings.defaultStoragePriority, "default_s_priority", 4, false);
			Scribe_Values.Look<bool>(ref Settings.checkOverCapacity, "check_over_capacity", true, false);
			Scribe_Values.Look<bool>(ref Settings.useEjectButton, "useEjectButton", true, false);
			Scribe_Values.Look<int>(ref Patch_Building_Storage_Gizmos.cutoffBuildingStorageGizmos, "cutoffContentGizmos", 12, false);
			Scribe_Values.Look<bool>(ref Settings.useDeepStorageRightClickLogic, "useRightClickLogic", true, false);
			Scribe_Values.Look<string>(ref Settings.architectMenuDesigCatDef, "architect_desig", "LWM_DS_Storage", false);
			Scribe_Values.Look<bool>(ref Settings.architectMenuAlwaysShowCategory, "architect_show", false, false);
			Scribe_Values.Look<bool>(ref Settings.architectMenuMoveALLStorageItems, "architect_moveall", true, false);
			Scribe_Values.Look<bool>(ref Settings.useBoringOldStackingGraphic, "useBoringOldStackingGraphic", false, false);
			Scribe_Values.Look<bool>(ref Settings.allowPerDSUSettings, "allowPerDSUSettings", false, false);
			if (Settings.allowPerDSUSettings && StaticConstructorOnStartupUtility.coreStaticAssetsLoaded)
			{
				Dialog_DS_Settings.ExposeDSUSettings(Settings.AllDeepStorageUnits);
			}
			Scribe_Values.Look<bool>(ref Settings.listerHaulablesPerformanceBoost, "listerHaulablesPerformanceBoost", false, false);
		}

		// Token: 0x04000002 RID: 2
		public static bool makeAllStorageDeepStorage = true;

		// Token: 0x04000003 RID: 3
		public const int myPriceForVanillaShelves = 60;

		// Token: 0x04000004 RID: 4
		public static bool robotsCanUse = false;

		// Token: 0x04000005 RID: 5
		public static bool storingTakesTime = true;

		// Token: 0x04000006 RID: 6
		private static bool disableMassLimits = false;

		// Token: 0x04000007 RID: 7
		public static float storingGlobalScale = 1f;

		// Token: 0x04000008 RID: 8
		public static bool storingTimeConsidersStackSize = true;

		// Token: 0x04000009 RID: 9
		public static StoragePriority defaultStoragePriority = 4;

		// Token: 0x0400000A RID: 10
		public static bool useEjectButton = true;

		// Token: 0x0400000B RID: 11
		public static bool useDeepStorageRightClickLogic = false;

		// Token: 0x0400000C RID: 12
		public static bool checkOverCapacity = true;

		// Token: 0x0400000D RID: 13
		public static bool useBoringOldStackingGraphic = false;

		// Token: 0x0400000E RID: 14
		public static bool listerHaulablesPerformanceBoost = false;

		// Token: 0x0400000F RID: 15
		public static bool allowPerDSUSettings = false;

		// Token: 0x04000010 RID: 16
		public static DefChangeTracker defTracker = new DefChangeTracker();

		// Token: 0x04000011 RID: 17
		public static bool multiplayerIsActive = false;

		// Token: 0x04000012 RID: 18
		private const string architectMenuDefaultDesigCatDef = "LWM_DS_Storage";

		// Token: 0x04000013 RID: 19
		private static string architectMenuDesigCatDef = "LWM_DS_Storage";

		// Token: 0x04000014 RID: 20
		private static bool architectMenuAlwaysShowCategory = false;

		// Token: 0x04000015 RID: 21
		private static bool architectMenuMoveALLStorageItems = true;

		// Token: 0x04000016 RID: 22
		private static DesignationCategoryDef architectMenuActualDef = null;

		// Token: 0x04000017 RID: 23
		private static bool architectMenuAlwaysShowTmp = false;

		// Token: 0x04000018 RID: 24
		private static bool architectMenuMoveALLTmp = true;

		// Token: 0x04000019 RID: 25
		private static Vector2 scrollPosition = new Vector2(0f, 0f);

		// Token: 0x0400001A RID: 26
		private static float totalContentHeight = 1000f;

		// Token: 0x0400001B RID: 27
		private const float ScrollBarWidthMargin = 18f;
	}
}
