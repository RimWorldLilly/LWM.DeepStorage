using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using HarmonyLib;
using RimWorld;
using Verse;

namespace LWM.DeepStorage
{
	// Token: 0x02000026 RID: 38
	[HarmonyPatch]
	public static class Patch_Building_Storage_Gizmos
	{
		// Token: 0x0600009C RID: 156 RVA: 0x0000926C File Offset: 0x0000746C
		private static bool Prepare(Harmony instance)
		{
			try
			{
				if (typeof(Building_Storage).GetNestedType("<GetGizmos>d__54", AccessTools.all).GetMethod("MoveNext", AccessTools.all) == null)
				{
					Log.Warning("LWM.DeepStorage: Transpiler could not find \"<GetGizmos>d__54\" :( -> skip Gizmos patch");
					return false;
				}
			}
			catch (Exception ex)
			{
				string text = "LWM.DeepStorage: Transpiler could not find \"<GetGizmos>d__54\" :( -> skip Gizmos patch: ";
				Exception ex2 = ex;
				Log.Warning(text + ((ex2 != null) ? ex2.ToString() : null));
				return false;
			}
			return Patch_Building_Storage_Gizmos.cutoffBuildingStorageGizmos >= 0;
		}

		// Token: 0x0600009D RID: 157 RVA: 0x000092F8 File Offset: 0x000074F8
		private static MethodBase TargetMethod()
		{
			Type type = typeof(Building_Storage).GetNestedTypes(AccessTools.all).FirstOrDefault<Type>((Type t) => typeof(IEnumerator<Gizmo>).IsAssignableFrom(t));
			if (type == null)
			{
				Log.Error("LWM.DeepStorage: Failed to find nested IEnumerator<Gizmo> for GetGizmos.");
				return null;
			}
			MethodInfo method = type.GetMethod("MoveNext", AccessTools.all);
			if (method == null)
			{
				Log.Error("LWM.DeepStorage: Failed to find MoveNext in nested type.");
			}
			return method;
		}

		// Token: 0x0600009E RID: 158 RVA: 0x00009376 File Offset: 0x00007576
		private static IEnumerable<CodeInstruction> Transpiler(IEnumerable<CodeInstruction> instructionsEnumerable)
		{
			Patch_Building_Storage_Gizmos.<Transpiler>d__4 <Transpiler>d__ = new Patch_Building_Storage_Gizmos.<Transpiler>d__4(-2);
			<Transpiler>d__.<>3__instructionsEnumerable = instructionsEnumerable;
			return <Transpiler>d__;
		}

		// Token: 0x0600009F RID: 159 RVA: 0x00009388 File Offset: 0x00007588
		private static bool IsOverThreshold(IEnumerable<Thing> things)
		{
			IEnumerator<Thing> enumerator = things.GetEnumerator();
			for (int i = 0; i <= Patch_Building_Storage_Gizmos.cutoffBuildingStorageGizmos; i++)
			{
				if (!enumerator.MoveNext())
				{
					return false;
				}
			}
			return true;
		}

		// Token: 0x060000A0 RID: 160 RVA: 0x000093B8 File Offset: 0x000075B8
		private static bool IsOverThresholdX(IEnumerator<Thing> thingsEnumerator)
		{
			for (int i = 0; i <= Patch_Building_Storage_Gizmos.cutoffBuildingStorageGizmos; i++)
			{
				if (!thingsEnumerator.MoveNext())
				{
					return false;
				}
			}
			return true;
		}

		// Token: 0x04000073 RID: 115
		public static int cutoffBuildingStorageGizmos = 12;

		// Token: 0x04000074 RID: 116
		public const int cutoffDefault = 12;
	}
}
