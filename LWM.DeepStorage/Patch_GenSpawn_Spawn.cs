using System;
using System.Collections.Generic;
using HarmonyLib;

namespace LWM.DeepStorage
{
	// Token: 0x02000014 RID: 20
	internal class Patch_GenSpawn_Spawn
	{
		// Token: 0x06000055 RID: 85 RVA: 0x00006218 File Offset: 0x00004418
		private static IEnumerable<CodeInstruction> Transpiler(IEnumerable<CodeInstruction> instructions)
		{
			Patch_GenSpawn_Spawn.<Transpiler>d__0 <Transpiler>d__ = new Patch_GenSpawn_Spawn.<Transpiler>d__0(-2);
			<Transpiler>d__.<>3__instructions = instructions;
			return <Transpiler>d__;
		}
	}
}
