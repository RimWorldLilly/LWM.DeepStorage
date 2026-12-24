using System;
using HarmonyLib;
using Verse;

namespace LWM.DeepStorage
{
	// Token: 0x02000039 RID: 57
	[HarmonyPatch(typeof(GenPlace), "TryPlaceDirect")]
	internal static class Patch_GenPlace_TryPlaceDirect
	{
		// Token: 0x060000CF RID: 207 RVA: 0x0000A5AC File Offset: 0x000087AC
		private static void Postfix(Map map, IntVec3 loc)
		{
			map.GetComponent<MapComponentDS>().DirtyCache(loc);
		}
	}
}
