using System;
using System.Collections.Generic;
using HarmonyLib;
using RimWorld;
using UnityEngine;
using Verse;

namespace LWM.DeepStorage
{
	// Token: 0x0200001B RID: 27
	[HarmonyPatch(typeof(Thing), "DrawGUIOverlay")]
	internal static class Add_DSU_GUI_Overlay
	{
		// Token: 0x0600005E RID: 94 RVA: 0x0000679C File Offset: 0x0000499C
		private static bool Prefix(Thing __instance)
		{
			if (Find.CameraDriver.CurrentZoom != null)
			{
				return true;
			}
			Building_Storage building_Storage = __instance as Building_Storage;
			if (building_Storage == null)
			{
				return true;
			}
			CompDeepStorage comp = building_Storage.GetComp<CompDeepStorage>();
			if (comp == null)
			{
				return true;
			}
			if (comp.CdsProps.overlayType == GuiOverlayType.Normal)
			{
				return true;
			}
			if (comp.CdsProps.overlayType == GuiOverlayType.None)
			{
				return false;
			}
			if (comp.CdsProps.overlayType == GuiOverlayType.CountOfAllStacks)
			{
				List<Thing> list = new List<Thing>();
				foreach (IntVec3 intVec in building_Storage.AllSlotCellsList())
				{
					list.AddRange(__instance.Map.thingGrid.ThingsListAtFast(intVec).FindAll((Thing t) => t.def.EverStorable(false)));
				}
				string text;
				if (list.Count == 0)
				{
					if (comp.CdsProps.showContents)
					{
						return false;
					}
					text = Translator.Translate("LWM_DS_Empty");
				}
				else if (list.Count == 1)
				{
					text = GenString.ToStringCached(1);
				}
				else if (Add_DSU_GUI_Overlay.AllSameType(list))
				{
					text = "x" + GenString.ToStringCached(list.Count);
				}
				else
				{
					text = "[ " + GenString.ToStringCached(list.Count) + " ]";
				}
				GenMapUI.DrawThingLabel(GenMapUI.LabelDrawPosFor(__instance, 0f), text, GenMapUI.DefaultThingLabelColor);
				return false;
			}
			if (comp.CdsProps.overlayType == GuiOverlayType.CountOfStacksPerCell)
			{
				foreach (IntVec3 intVec2 in building_Storage.AllSlotCellsList())
				{
					List<Thing> list = __instance.Map.thingGrid.ThingsListAtFast(intVec2).FindAll((Thing t) => t.def.EverStorable(false));
					string text;
					if (list.Count == 0)
					{
						if (comp.CdsProps.showContents)
						{
							continue;
						}
						text = Translator.Translate("LWM_DS_Empty");
					}
					else if (list.Count == 1)
					{
						text = GenString.ToStringCached(1);
					}
					else if (Add_DSU_GUI_Overlay.AllSameType(list))
					{
						text = "x" + GenString.ToStringCached(list.Count);
					}
					else
					{
						text = "[ " + GenString.ToStringCached(list.Count) + " ]";
					}
					Vector2 vector = GenMapUI.LabelDrawPosFor(intVec2);
					vector.y += 10f;
					GenMapUI.DrawThingLabel(vector, text, GenMapUI.DefaultThingLabelColor);
				}
				return false;
			}
			if (comp.CdsProps.overlayType == GuiOverlayType.SumOfAllItems)
			{
				List<Thing> list = new List<Thing>();
				foreach (IntVec3 intVec3 in building_Storage.slotGroup.CellsList)
				{
					list.AddRange(__instance.Map.thingGrid.ThingsListAtFast(intVec3).FindAll((Thing t) => t.def.EverStorable(false)));
				}
				string text;
				if (list.Count == 0)
				{
					if (comp.CdsProps.showContents)
					{
						return false;
					}
					text = Translator.Translate("LWM_DS_Empty");
				}
				else
				{
					int num = list[0].stackCount;
					bool flag = true;
					for (int i = 1; i < list.Count; i++)
					{
						if (list[i].def != list[0].def)
						{
							flag = false;
						}
						num += list[i].stackCount;
					}
					if (flag)
					{
						text = GenString.ToStringCached(num);
					}
					else
					{
						text = "[ " + GenString.ToStringCached(num) + " ]";
					}
				}
				GenMapUI.DrawThingLabel(GenMapUI.LabelDrawPosFor(__instance, 0f), text, GenMapUI.DefaultThingLabelColor);
				return false;
			}
			if (comp.CdsProps.overlayType == GuiOverlayType.SumOfItemsPerCell)
			{
				bool flag2 = false;
				using (List<IntVec3>.Enumerator enumerator = building_Storage.AllSlotCellsList().GetEnumerator())
				{
					IL_0542:
					while (enumerator.MoveNext())
					{
						IntVec3 intVec4 = enumerator.Current;
						bool flag3 = false;
						List<Thing> list = __instance.Map.thingGrid.ThingsListAtFast(intVec4).FindAll((Thing t) => t.def.EverStorable(false));
						if (list.Count > 0)
						{
							flag2 = true;
							int num2 = 0;
							string text;
							for (int j = 0; j < list.Count; j++)
							{
								if (flag3 || list[j].def.stackLimit == 1)
								{
									if (list.Count == 1)
									{
										text = GenString.ToStringCached(1);
									}
									else if (Add_DSU_GUI_Overlay.AllSameType(list))
									{
										text = "x" + GenString.ToStringCached(list.Count);
									}
									else
									{
										text = "[ " + GenString.ToStringCached(list.Count) + " ]";
									}
									Vector2 vector2 = GenMapUI.LabelDrawPosFor(intVec4);
									vector2.y += 10f;
									GenMapUI.DrawThingLabel(vector2, text, GenMapUI.DefaultThingLabelColor);
									goto IL_0542;
								}
								num2 += list[j].stackCount;
							}
							if (Add_DSU_GUI_Overlay.AllSameType(list))
							{
								text = GenString.ToStringCached(num2);
							}
							else
							{
								text = "[ " + GenString.ToStringCached(num2) + " ]";
							}
							Vector2 vector3 = GenMapUI.LabelDrawPosFor(intVec4);
							vector3.y += 10f;
							GenMapUI.DrawThingLabel(vector3, text, GenMapUI.DefaultThingLabelColor);
						}
					}
				}
				if (!flag2 && !comp.CdsProps.showContents)
				{
					string text = Translator.Translate("LWM_DS_Empty");
					GenMapUI.DrawThingLabel(GenMapUI.LabelDrawPosFor(__instance, 0f), text, GenMapUI.DefaultThingLabelColor);
				}
				return false;
			}
			Log.Warning("LWM DeepStorage: could not find GuiOverlayType of " + comp.CdsProps.overlayType.ToString());
			return true;
		}

		// Token: 0x0600005F RID: 95 RVA: 0x00006DCC File Offset: 0x00004FCC
		private static bool AllSameType(List<Thing> l)
		{
			if (l.Count < 2)
			{
				return true;
			}
			for (int i = 1; i < l.Count; i++)
			{
				if (l[i].def != l[0].def)
				{
					return false;
				}
			}
			return true;
		}
	}
}
