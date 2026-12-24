using System;
using UnityEngine;
using Verse;

namespace LWM.DeepStorage
{
	// Token: 0x02000028 RID: 40
	public class Dialog_CompSettingsMaybe : Window
	{
		// Token: 0x060000A6 RID: 166 RVA: 0x00009B94 File Offset: 0x00007D94
		public Dialog_CompSettingsMaybe(CompDeepStorage cds)
			: base(null)
		{
			this.forcePause = true;
			this.doCloseX = true;
			this.absorbInputAroundWindow = true;
			this.closeOnAccept = true;
			this.closeOnClickedOutside = true;
			this.cds = cds;
		}

		// Token: 0x060000A7 RID: 167 RVA: 0x00009BC8 File Offset: 0x00007DC8
		public override void DoWindowContents(Rect inRect)
		{
			Rect rect;
			rect..ctor(10f, 10f, inRect.x - 10f, inRect.y - 10f);
			GUI.BeginGroup(rect);
			GUI.color = Color.white;
			Text.Font = 2;
			float num = 0f;
			Widgets.Label(0f, ref num, rect.width, Translator.Translate("LWMDSBuildingSettings"), Translator.Translate("LWMDSBuildingSettingsDesc"));
			Text.Font = 1;
			Widgets.DrawLineHorizontal(0f, num + 6f, rect.width - 10f);
			num += 12f;
		}

		// Token: 0x04000078 RID: 120
		private CompDeepStorage cds;
	}
}
