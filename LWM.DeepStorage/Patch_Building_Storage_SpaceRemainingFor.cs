using System;
using HarmonyLib;
using RimWorld;
using Verse;

namespace LWM.DeepStorage
{
	// Token: 0x02000038 RID: 56
	[HarmonyPatch(typeof(Building_Storage), "SpaceRemainingFor")]
	internal static class Patch_Building_Storage_SpaceRemainingFor
	{
		// Token: 0x060000CD RID: 205 RVA: 0x0000A52F File Offset: 0x0000872F
		private static bool Prepare()
		{
			return !Settings.multiplayerIsActive;
		}

		// Token: 0x060000CE RID: 206 RVA: 0x0000A53C File Offset: 0x0000873C
		private static bool Prefix(Building_Storage __instance, ref int __result)
		{
			CompDeepStorage comp = __instance.GetComp<CompDeepStorage>();
			if (comp == null)
			{
				return true;
			}
			__result = 0;
			MapComponentDS component = __instance.Map.GetComponent<MapComponentDS>();
			foreach (IntVec3 intVec in __instance.AllSlotCells())
			{
				__result += component.EmptyStacksAt(comp, intVec);
			}
			return false;
		}
	}
}
