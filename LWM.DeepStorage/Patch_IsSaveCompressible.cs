using System;
using System.Collections.Generic;
using HarmonyLib;
using Verse;

namespace LWM.DeepStorage
{
	// Token: 0x0200000C RID: 12
	[HarmonyPatch(typeof(CompressibilityDeciderUtility), "IsSaveCompressible")]
	internal class Patch_IsSaveCompressible
	{
		// Token: 0x0600003B RID: 59 RVA: 0x00005134 File Offset: 0x00003334
		private static void Postfix(ref bool __result, Thing t)
		{
			if (!__result)
			{
				return;
			}
			if (!t.Spawned)
			{
				return;
			}
			List<Thing> list = t.Map.thingGrid.ThingsListAt(t.Position);
			int num = 0;
			using (List<Thing>.Enumerator enumerator = list.GetEnumerator())
			{
				while (enumerator.MoveNext())
				{
					if (enumerator.Current.def.EverHaulable)
					{
						num++;
					}
					if (num > 1)
					{
						__result = false;
						return;
					}
				}
			}
		}
	}
}
