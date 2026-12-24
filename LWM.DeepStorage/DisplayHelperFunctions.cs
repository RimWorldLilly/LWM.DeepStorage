using System;
using UnityEngine;
using Verse;

namespace LWM.DeepStorage
{
	// Token: 0x02000005 RID: 5
	internal static class DisplayHelperFunctions
	{
		// Token: 0x06000013 RID: 19 RVA: 0x0000383C File Offset: 0x00001A3C
		public static bool EnumRadioButton<T>(this Listing_Standard ls, ref T val, string label, string tooltip = "", bool showEnumValues = true, string[] buttonLabels = null)
		{
			if (!(val is Enum))
			{
				Log.Error("LWM.DisplayHelperFunction: EnumRadioButton passed non-enum value");
				return false;
			}
			bool flag = false;
			if (tooltip == "")
			{
				ls.Label(label, -1f, null);
			}
			else
			{
				ls.Label(label, -1f, tooltip);
			}
			Array values = Enum.GetValues(val.GetType());
			int num = 0;
			foreach (object obj in values)
			{
				T t = (T)((object)obj);
				string text;
				if (showEnumValues || buttonLabels == null)
				{
					text = t.ToString();
					if (buttonLabels != null)
					{
						text = text + ": " + buttonLabels[num];
					}
				}
				else
				{
					text = buttonLabels[num];
				}
				if (ls.RadioButton(text, val.ToString() == t.ToString(), 0f, null, null))
				{
					val = t;
					flag = true;
				}
				num++;
			}
			return flag;
		}

		// Token: 0x06000014 RID: 20 RVA: 0x0000397C File Offset: 0x00001B7C
		public static void MyLabel(float width, ref float y, string label, string tooltip = null)
		{
			float num = Text.CalcHeight(label, width);
			Rect rect;
			rect..ctor(0f, y, width, y + num);
			Widgets.Label(rect, label);
			if (tooltip != null && tooltip != "")
			{
				TooltipHandler.TipRegion(rect, tooltip);
			}
			y += num + 2f;
		}

		// Token: 0x0400001C RID: 28
		public const float LabelHeight = 22f;
	}
}
