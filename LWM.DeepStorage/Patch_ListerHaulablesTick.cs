using System;
using System.Collections.Generic;
using HarmonyLib;
using Verse;

namespace LWM.DeepStorage
{
	// Token: 0x0200001D RID: 29
	internal static class Patch_ListerHaulablesTick
	{
		// Token: 0x06000063 RID: 99 RVA: 0x00006FCA File Offset: 0x000051CA
		private static bool Prefix()
		{
			return !Settings.listerHaulablesPerformanceBoost || Find.TickManager.TicksGame % 250 == 0;
		}

		// Token: 0x06000064 RID: 100 RVA: 0x00006FE8 File Offset: 0x000051E8
		private static IEnumerable<CodeInstruction> Transpiler(IEnumerable<CodeInstruction> instructions)
		{
			Patch_ListerHaulablesTick.<Transpiler>d__1 <Transpiler>d__ = new Patch_ListerHaulablesTick.<Transpiler>d__1(-2);
			<Transpiler>d__.<>3__instructions = instructions;
			return <Transpiler>d__;
		}
	}
}
