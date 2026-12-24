using System;
using HarmonyLib;
using Verse;

namespace LWM.DeepStorage
{
	// Token: 0x02000030 RID: 48
	[HarmonyPatch(typeof(Thing), "SplitOff")]
	public static class Patch_Thing_SplitOff
	{
		// Token: 0x060000BB RID: 187 RVA: 0x0000A0BC File Offset: 0x000082BC
		private static bool Prefix(Thing __instance, ref Thing __result, int count)
		{
			if (count <= 0)
			{
				__result = __instance;
				return false;
			}
			try
			{
				if (__instance.Spawned && __instance.def.category == 2)
				{
					Map map = __instance.Map;
					if (map != null)
					{
						MapComponentDS component = map.GetComponent<MapComponentDS>();
						if (component != null)
						{
							component.DirtyCache(__instance.Position);
						}
					}
				}
			}
			catch
			{
			}
			return true;
		}

		// Token: 0x060000BC RID: 188 RVA: 0x0000A124 File Offset: 0x00008324
		private static Exception Finalizer(Thing __instance, int count, ref Thing __result, Exception __exception)
		{
			if (__exception == null)
			{
				return null;
			}
			if (__exception is ArgumentException && count <= 0)
			{
				Log.Warning(string.Format("[DeepStorage] Caught SplitOff(count={0}) on {1}; returning original stack and continuing.", count, __instance));
				__result = __instance;
				return null;
			}
			return __exception;
		}
	}
}
