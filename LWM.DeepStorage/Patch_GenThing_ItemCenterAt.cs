using System;
using System.Collections.Generic;
using HarmonyLib;
using RimWorld;

namespace LWM.DeepStorage
{
	// Token: 0x02000025 RID: 37
	[HarmonyPatch(typeof(GenThing), "ItemCenterAt")]
	public static class Patch_GenThing_ItemCenterAt
	{
		// Token: 0x0600009B RID: 155 RVA: 0x0000925C File Offset: 0x0000745C
		private static IEnumerable<CodeInstruction> Transpiler(IEnumerable<CodeInstruction> instructions)
		{
			Patch_GenThing_ItemCenterAt.<Transpiler>d__0 <Transpiler>d__ = new Patch_GenThing_ItemCenterAt.<Transpiler>d__0(-2);
			<Transpiler>d__.<>3__instructions = instructions;
			return <Transpiler>d__;
		}
	}
}
