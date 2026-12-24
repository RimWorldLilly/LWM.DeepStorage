using System;
using HarmonyLib;
using RimWorld;
using Verse;

namespace LWM.DeepStorage
{
	// Token: 0x02000032 RID: 50
	[HarmonyPatch(typeof(Blueprint_Storage), "MakeSolidThing")]
	public static class Patch_Blueprint_Storage_MakeSolidThing
	{
		// Token: 0x060000BF RID: 191 RVA: 0x0000A1A4 File Offset: 0x000083A4
		public static void Postfix(Thing __result, Blueprint_Storage __instance)
		{
			CompDeepStorage compDeepStorage;
			if (__instance.Map.GetComponent<MapComponentDS>().settingsForBlueprintsAndFrames.Remove(__instance, ref compDeepStorage))
			{
				compDeepStorage.parent = (ThingWithComps)__result;
				__instance.Map.GetComponent<MapComponentDS>().settingsForBlueprintsAndFrames[(ThingWithComps)__result] = compDeepStorage;
			}
		}
	}
}
