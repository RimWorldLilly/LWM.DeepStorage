using System;
using HarmonyLib;
using RimWorld;
using Verse;

namespace LWM.DeepStorage
{
	// Token: 0x02000037 RID: 55
	internal static class Patch_StorageGroupUtility_SetStorageGroup
	{
		// Token: 0x0200006B RID: 107
		[HarmonyPatch(typeof(StorageGroupUtility), "SetStorageGroup")]
		public static class Patch_IStorageGroupMember_SetStorageGroup
		{
			// Token: 0x060001E2 RID: 482 RVA: 0x00010198 File Offset: 0x0000E398
			public static void Prefix(StorageGroup newGroup, IStorageGroupMember member)
			{
				if (newGroup != null)
				{
					CompDeepStorage orTryMakeCompFromGroupMember = DSStorageGroupUtility.GetOrTryMakeCompFromGroupMember(member);
					if (orTryMakeCompFromGroupMember != null && newGroup.members.Count > 0)
					{
						Thing thing = newGroup.members[0] as Thing;
						if (thing != null && thing.Spawned)
						{
							orTryMakeCompFromGroupMember.CopySettingsFrom(DSStorageGroupUtility.GetOrTryMakeCompFromGroupMember(newGroup.members[0]));
						}
					}
				}
			}
		}
	}
}
