using System;
using HarmonyLib;
using RimWorld;
using Verse;

namespace LWM.DeepStorage
{
	// Token: 0x0200002A RID: 42
	[HarmonyPatch(typeof(Building_Storage), "Notify_ReceivedThing")]
	public static class Patch_Building_Storage_Notify_ReceivedThing
	{
		// Token: 0x060000A9 RID: 169 RVA: 0x00009CAE File Offset: 0x00007EAE
		private static void Postfix(Thing newItem, Building_Storage __instance)
		{
			__instance.Map.GetComponent<MapComponentDS>().DirtyCache(newItem.Position);
		}
	}
}
