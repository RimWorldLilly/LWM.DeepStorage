using System;
using HarmonyLib;
using RimWorld;
using Verse;

namespace LWM.DeepStorage
{
	// Token: 0x02000035 RID: 53
	[HarmonyPatch(typeof(Frame), "CompleteConstruction")]
	public static class Patch_Frame_CompleteConstruction
	{
		// Token: 0x060000C2 RID: 194 RVA: 0x0000A21C File Offset: 0x0000841C
		private static void Prefix(Frame __instance)
		{
			Patch_Frame_CompleteConstruction.compDS = null;
			if (__instance == null)
			{
				Log.Error("DeepStorage: null Frame instance in CompleteConstruction");
				return;
			}
			if (__instance.Map == null)
			{
				return;
			}
			MapComponentDS component = __instance.Map.GetComponent<MapComponentDS>();
			if (component != null)
			{
				component.settingsForBlueprintsAndFrames.Remove(__instance, ref Patch_Frame_CompleteConstruction.compDS);
			}
		}

		// Token: 0x060000C3 RID: 195 RVA: 0x0000A268 File Offset: 0x00008468
		private static void Postfix(Frame __instance)
		{
			if (Patch_Frame_CompleteConstruction.compDS == null || ((__instance != null) ? __instance.Map : null) == null)
			{
				return;
			}
			foreach (Thing thing in GridsUtility.GetThingList(__instance.Position, __instance.Map))
			{
				Building_Storage building_Storage = thing as Building_Storage;
				if (building_Storage != null)
				{
					Log.Message(string.Format("DeepStorage: transferring compDS settings from Frame to new {0}", building_Storage));
					CompDeepStorage compDeepStorage = ThingCompUtility.TryGetComp<CompDeepStorage>(building_Storage);
					if (compDeepStorage == null)
					{
						break;
					}
					compDeepStorage.CopySettingsFrom(Patch_Frame_CompleteConstruction.compDS);
					break;
				}
			}
		}

		// Token: 0x0400007D RID: 125
		public static CompDeepStorage compDS;
	}
}
