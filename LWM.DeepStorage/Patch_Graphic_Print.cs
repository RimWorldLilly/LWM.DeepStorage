using System;
using System.Collections.Generic;
using HarmonyLib;
using Verse;

namespace LWM.DeepStorage
{
	// Token: 0x0200002C RID: 44
	[HarmonyPatch(typeof(Graphic), "Print")]
	public static class Patch_Graphic_Print
	{
		// Token: 0x060000AB RID: 171 RVA: 0x00009D24 File Offset: 0x00007F24
		public static bool Prepare()
		{
			return Settings.useBoringOldStackingGraphic;
		}

		// Token: 0x060000AC RID: 172 RVA: 0x00009D2B File Offset: 0x00007F2B
		private static IEnumerable<CodeInstruction> Transpiler(IEnumerable<CodeInstruction> instructions)
		{
			Patch_Graphic_Print.<Transpiler>d__1 <Transpiler>d__ = new Patch_Graphic_Print.<Transpiler>d__1(-2);
			<Transpiler>d__.<>3__instructions = instructions;
			return <Transpiler>d__;
		}
	}
}
