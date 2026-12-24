using System;
using UnityEngine;
using Verse;

namespace LWM.DeepStorage
{
	// Token: 0x02000003 RID: 3
	public class DeepStorageMod : Mod
	{
		// Token: 0x06000002 RID: 2 RVA: 0x000020D1 File Offset: 0x000002D1
		public DeepStorageMod(ModContentPack content)
			: base(content)
		{
			this.settings = base.GetSettings<Settings>();
		}

		// Token: 0x06000003 RID: 3 RVA: 0x000020E6 File Offset: 0x000002E6
		public override string SettingsCategory()
		{
			return "LWM's Deep Storage";
		}

		// Token: 0x06000004 RID: 4 RVA: 0x000020ED File Offset: 0x000002ED
		public override void DoSettingsWindowContents(Rect inRect)
		{
			Settings.DoSettingsWindowContents(inRect);
		}

		// Token: 0x04000001 RID: 1
		private Settings settings;
	}
}
