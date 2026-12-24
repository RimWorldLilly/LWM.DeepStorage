using System;
using System.Collections.Generic;
using System.Linq;
using HarmonyLib;
using RimWorld;
using RimWorld.Planet;
using UnityEngine;
using Verse;

namespace LWM.DeepStorage
{
	// Token: 0x0200000F RID: 15
	[StaticConstructorOnStartup]
	public class ITab_DeepStorage_Inventory : ITab
	{
		// Token: 0x06000043 RID: 67 RVA: 0x00005428 File Offset: 0x00003628
		public ITab_DeepStorage_Inventory()
		{
			this.size = new Vector2(460f, 450f);
			this.labelKey = "Contents";
		}

		// Token: 0x06000044 RID: 68 RVA: 0x0000547C File Offset: 0x0000367C
		protected override void FillTab()
		{
			this.buildingStorage = base.SelThing as Building_Storage;
			if (this.buildingStorage == null)
			{
				return;
			}
			Text.Font = 1;
			Rect rect;
			rect..ctor(10f, 10f, this.size.x - 10f, this.size.y - 10f);
			GUI.BeginGroup(rect);
			Text.Font = 1;
			GUI.color = Color.white;
			float num = 0f;
			Widgets.ListSeparator(ref num, rect.width, Translator.Translate(this.labelKey));
			num += 5f;
			CompDeepStorage comp = this.buildingStorage.GetComp<CompDeepStorage>();
			string text;
			string text2;
			List<Thing> list = ((comp != null) ? comp.GetContentsHeader(out text, out text2) : ITab_Inventory_HeaderUtil.GenericContentsHeader(this.buildingStorage, out text, out text2));
			Rect rect2;
			rect2..ctor(8f, num, rect.width - 16f, Text.CalcHeight(text, rect.width - 16f));
			Widgets.Label(rect2, text);
			num += rect2.height;
			list = list.OrderBy<Thing, string>((Thing x) => x.def.defName).ThenByDescending<Thing, int>(delegate(Thing x)
			{
				QualityCategory qualityCategory;
				if (!QualityUtility.TryGetQuality(x, ref qualityCategory))
				{
					return 0;
				}
				return qualityCategory;
			}).ThenByDescending<Thing, float>((Thing x) => (float)x.HitPoints / (float)x.MaxHitPoints)
				.ToList<Thing>();
			Rect rect3;
			rect3..ctor(0f, 10f + num, rect.width, rect.height - num);
			Rect rect4;
			rect4..ctor(0f, 0f, rect.width - 16f, this.scrollViewHeight);
			try
			{
				Widgets.BeginScrollView(rect3, ref this.scrollPosition, rect4, true);
				num = 0f;
				if (list.Count < 1)
				{
					Widgets.Label(rect4, Translator.Translate("NoItemsAreStoredHere"));
					num += 22f;
				}
				else
				{
					this.ambientTemp = this.buildingStorage.AmbientTemperature;
					foreach (Thing thing in list)
					{
						this.DrawThingRow(ref num, rect4.width, thing);
					}
				}
				if (Event.current.type == 8)
				{
					this.scrollViewHeight = num + 25f;
				}
			}
			finally
			{
				Widgets.EndScrollView();
			}
			GUI.EndGroup();
			GUI.color = Color.white;
			Text.Anchor = 0;
		}

		// Token: 0x06000045 RID: 69 RVA: 0x00005728 File Offset: 0x00003928
		private void DrawThingRow(ref float y, float width, Thing thing)
		{
			width -= 24f;
			Widgets.InfoCardButton(width, y, thing);
			width -= 24f;
			Rect rect;
			rect..ctor(width, y, 24f, 24f);
			bool flag = !ForbidUtility.IsForbidden(thing, Faction.OfPlayer);
			bool flag2 = flag;
			TooltipHandler.TipRegion(rect, flag ? Translator.Translate("CommandNotForbiddenDesc") : Translator.Translate("CommandForbiddenDesc"));
			Widgets.Checkbox(rect.x, rect.y, ref flag, 24f, false, true, null, null);
			if (flag != flag2)
			{
				ForbidUtility.SetForbidden(thing, !flag, false);
			}
			if (Settings.useEjectButton)
			{
				width -= 24f;
				Rect rect2 = new Rect(width, y, 24f, 24f);
				TooltipHandler.TipRegion(rect2, Translator.Translate("LWM.ContentsDropDesc"));
				if (Widgets.ButtonImage(rect2, ITab_DeepStorage_Inventory.Drop, Color.gray, Color.white, false, null))
				{
					ITab_DeepStorage_Inventory.EjectTarget(thing);
				}
			}
			width -= 60f;
			Rect rect3;
			rect3..ctor(width, y, 60f, 28f);
			CaravanThingsTabUtility.DrawMass(thing, rect3);
			CompRottable compRottable = ThingCompUtility.TryGetComp<CompRottable>(thing);
			if (compRottable != null)
			{
				this.DrawRotLabel(ref width, y, compRottable);
			}
			Rect rect4;
			rect4..ctor(0f, y, width, 28f);
			if (Mouse.IsOver(rect4))
			{
				GUI.color = ITab_Pawn_Gear.HighlightColor;
				GUI.DrawTexture(rect4, TexUI.HighlightTex);
			}
			if (thing.def.DrawMatSingle != null && thing.def.DrawMatSingle.mainTexture != null)
			{
				Widgets.ThingIcon(new Rect(4f, y, 28f, 28f), thing, 1f, null, false, 1f, false);
			}
			Text.Anchor = 3;
			GUI.color = ITab_Pawn_Gear.ThingLabelColor;
			Rect rect5;
			rect5..ctor(36f, y, rect4.width - 36f, rect4.height);
			string labelCap = thing.LabelCap;
			Text.WordWrap = false;
			Widgets.Label(rect5, GenText.Truncate(labelCap, rect5.width, null));
			if (Widgets.ButtonInvisible(rect4, true))
			{
				Find.Selector.ClearSelection();
				Find.Selector.Select(thing, true, true);
			}
			Text.WordWrap = true;
			string text = thing.DescriptionDetailed;
			if (thing.def.useHitPoints)
			{
				text += string.Format("\n{0} / {1}", thing.HitPoints, thing.MaxHitPoints);
			}
			TooltipHandler.TipRegion(rect4, text);
			y += 28f;
		}

		// Token: 0x06000046 RID: 70 RVA: 0x000059BC File Offset: 0x00003BBC
		private void DrawRotLabel(ref float width, float y, CompRottable compRottable)
		{
			Text.Anchor = 3;
			if (compRottable.Stage != null)
			{
				string text = Translator.Translate("LWM.AlreadyRottenShort");
				Vector2 vector = Text.CalcSize(text);
				width -= vector.x;
				Rect rect;
				rect..ctor(width, y, vector.x, vector.y);
				GUI.color = ITab_DeepStorage_Inventory.RottenColor;
				Widgets.Label(rect, text);
				TooltipHandler.TipRegionByKey(rect, "LWM.AlreadyRottenDesc");
			}
			else
			{
				float num = ((this.ambientTemp <= ITab_DeepStorage_Inventory.tempForHowLongWillLast) ? ((float)Math.Min(int.MaxValue, compRottable.TicksUntilRotAtTemp(ITab_DeepStorage_Inventory.tempForHowLongWillLast)) / 60000f) : (-1f));
				float num2 = (float)Math.Min(int.MaxValue, compRottable.TicksUntilRotAtTemp(this.ambientTemp)) / 60000f;
				bool flag = num2 >= 99f && num >= 99f;
				width -= (flag ? 30f : 42f);
				Rect rect;
				rect..ctor(width, y, flag ? 28f : 40f, 28f);
				if (flag)
				{
					GUI.color = TransferableOneWayWidget.ItemMassColor;
					Widgets.Label(rect, "--");
					TooltipHandler.TipRegion(rect, TranslatorFormattedStringExtensions.Translate("LWM.DaysUntilWillNotRotSoonDesc", GenText.ToStringTemperature(this.ambientTemp, "F0")));
				}
				else
				{
					GUI.color = ((this.ambientTemp <= 0f) ? ITab_DeepStorage_Inventory.ColdColor : Color.yellow);
					Widgets.Label(rect, num2.ToString("0.#"));
					TooltipHandler.TipRegion(rect, Translator.Translate("DaysUntilRotTip"));
				}
			}
			GUI.color = Color.white;
			Text.Anchor = 0;
		}

		// Token: 0x06000047 RID: 71 RVA: 0x00005B68 File Offset: 0x00003D68
		public static void EjectTarget(Thing thing)
		{
			IntVec3 position = thing.Position;
			Map map = thing.Map;
			thing.DeSpawn(0);
			if (!GenPlace.TryPlaceThing(thing, position, map, 1, null, (IntVec3 c) => !GenCollection.Any<Thing>(map.thingGrid.ThingsListAtFast(c), (Thing t) => t is Building_Storage), null, 1))
			{
				GenSpawn.Spawn(thing, position, map, 0);
			}
			if (!thing.Spawned || thing.Position == position)
			{
				Messages.Message("You have filled the map.", new LookTargets(position, map), MessageTypeDefOf.NegativeEvent, true);
			}
		}

		// Token: 0x0400002C RID: 44
		private static Texture2D Drop = (Texture2D)AccessTools.Field(AccessTools.TypeByName("Verse.TexButton"), "Drop").GetValue(null);

		// Token: 0x0400002D RID: 45
		private Vector2 scrollPosition = Vector2.zero;

		// Token: 0x0400002E RID: 46
		private float scrollViewHeight = 1000f;

		// Token: 0x0400002F RID: 47
		private Building_Storage buildingStorage;

		// Token: 0x04000030 RID: 48
		private float ambientTemp = 21f;

		// Token: 0x04000031 RID: 49
		public static float tempForHowLongWillLast = 21f;

		// Token: 0x04000032 RID: 50
		private const float TopPadding = 20f;

		// Token: 0x04000033 RID: 51
		public static readonly Color ThingLabelColor = new Color(0.9f, 0.9f, 0.9f, 1f);

		// Token: 0x04000034 RID: 52
		public static readonly Color HighlightColor = new Color(0.5f, 0.5f, 0.5f, 1f);

		// Token: 0x04000035 RID: 53
		public static readonly Color ColdColor = new Color(0.4f, 0.6f, 0.75f);

		// Token: 0x04000036 RID: 54
		public static readonly Color RottenColor = new Color32(214, 90, 24, byte.MaxValue);
	}
}
