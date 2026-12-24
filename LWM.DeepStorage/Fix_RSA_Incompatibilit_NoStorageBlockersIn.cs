using System;
using System.Linq;
using System.Reflection;
using HarmonyLib;
using RimWorld;
using Verse;

namespace LWM.DeepStorage
{
	// Token: 0x02000008 RID: 8
	internal static class Fix_RSA_Incompatibilit_NoStorageBlockersIn
	{
		// Token: 0x0600002D RID: 45 RVA: 0x00004AEC File Offset: 0x00002CEC
		private static bool Prepare(Harmony instance)
		{
			Assembly assembly = AppDomain.CurrentDomain.GetAssemblies().ToList<Assembly>().Find((Assembly x) => x.FullName.Split(',', StringSplitOptions.None).First<string>() == "RSA");
			if (assembly == null)
			{
				return false;
			}
			MethodInfo method = AccessTools.Method(typeof(StoreUtility), "NoStorageBlockersIn", null, null);
			Log.Message("LWM DeepStorage: Activating Compatibility Patch for RimWorld Search Agency");
			Fix_RSA_Incompatibilit_NoStorageBlockersIn.oldPatch = AccessTools.Method(assembly.GetType("RSA.StoreUtility_NoStorageBlockersIn"), "FilledEnough", null, null);
			if (Fix_RSA_Incompatibilit_NoStorageBlockersIn.oldPatch == null)
			{
				Log.Error("LWM DeepStorage: Thought I had RimWorld Search Agency, but no FilledEnough. Patch failed, please let author (LWM) know.");
				return false;
			}
			LongEventHandler.ExecuteWhenFinished(delegate
			{
				instance.Unpatch(method, Fix_RSA_Incompatibilit_NoStorageBlockersIn.oldPatch);
			});
			return true;
		}

		// Token: 0x0600002E RID: 46 RVA: 0x00004BB4 File Offset: 0x00002DB4
		private static void Postfix(ref bool __result, IntVec3 c, Map map, Thing thing)
		{
			if (!__result)
			{
				return;
			}
			if (Utils.CanStoreMoreThanOneThingAt(map, c))
			{
				return;
			}
			object[] array = new object[] { true, c, map, thing };
			Fix_RSA_Incompatibilit_NoStorageBlockersIn.oldPatch.Invoke(null, array);
			__result = (bool)array[0];
		}

		// Token: 0x04000027 RID: 39
		public static MethodInfo oldPatch;
	}
}
