using System;
using System.Collections.Generic;
using HarmonyLib;
using RimWorld;
using Verse;

namespace LWM.DeepStorage
{
	// Token: 0x02000034 RID: 52
	[HarmonyPatch(typeof(Blueprint_Storage), "GetGizmos")]
	public static class Patch_Blueprint_storage_GetGizmos
	{
		// Token: 0x060000C1 RID: 193 RVA: 0x0000A20C File Offset: 0x0000840C
		public static IEnumerable<Gizmo> Postfix(IEnumerable<Gizmo> __result, Blueprint_Storage __instance)
		{
			Patch_Blueprint_storage_GetGizmos.<Postfix>d__0 <Postfix>d__ = new Patch_Blueprint_storage_GetGizmos.<Postfix>d__0(-2);
			<Postfix>d__.<>3____result = __result;
			return <Postfix>d__;
		}
	}
}
