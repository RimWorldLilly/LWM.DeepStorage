using System;
using HarmonyLib;
using Verse;

namespace LWM.DeepStorage
{
	// Token: 0x0200002F RID: 47
	[HarmonyPatch(typeof(Thing), "set_Position")]
	public static class Patch_Thing_set_Position
	{
		// Token: 0x060000B9 RID: 185 RVA: 0x0000A08D File Offset: 0x0000828D
		private static void Prefix(Thing __instance)
		{
			if (__instance.Spawned && __instance.def.category == 2)
			{
				__instance.Map.GetComponent<MapComponentDS>().DirtyCache(__instance.Position);
			}
		}

		// Token: 0x060000BA RID: 186 RVA: 0x0000A08D File Offset: 0x0000828D
		private static void Postfix(Thing __instance)
		{
			if (__instance.Spawned && __instance.def.category == 2)
			{
				__instance.Map.GetComponent<MapComponentDS>().DirtyCache(__instance.Position);
			}
		}
	}
}
