using System;
using HarmonyLib;
using UnityEngine;
using Verse;

namespace LWM.DeepStorage
{
	// Token: 0x0200001A RID: 26
	[HarmonyPatch(typeof(Thing), "get_DrawPos")]
	internal static class Ensure_Top_Item_In_DSU_Draws_Correctly
	{
		// Token: 0x0600005D RID: 93 RVA: 0x0000677C File Offset: 0x0000497C
		private static void Postfix(Thing __instance, ref Vector3 __result)
		{
			if (Utils.TopThingInDeepStorage.Contains(__instance))
			{
				__result.y += 0.05f;
			}
		}
	}
}
