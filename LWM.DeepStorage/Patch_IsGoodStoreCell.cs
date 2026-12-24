using System;
using System.Collections.Generic;
using System.Reflection.Emit;
using HarmonyLib;
using RimWorld;
using Verse;

namespace LWM.DeepStorage
{
	// Token: 0x02000011 RID: 17
	[HarmonyPatch(typeof(StoreUtility), "IsGoodStoreCell")]
	internal class Patch_IsGoodStoreCell
	{
		// Token: 0x0600004A RID: 74 RVA: 0x00005C50 File Offset: 0x00003E50
		private static bool Prepare(Harmony instance)
		{
			if (!Settings.robotsCanUse || Patch_IsGoodStoreCell.specialTest != null)
			{
				return true;
			}
			List<Type> list = new List<Type>();
			if (ModLister.HasActiveModWithName("Misc. Robots"))
			{
				Type type = Type.GetType("AIRobot.X2_AIRobot, AIRobot");
				if (type == null)
				{
					Log.Error("LWM's Deep Storage tried to find the Type 'AIRobot.X2_AIRobot, AIRobot', but failed even tho Misc. Robots is loaded.\nPlease let LWM know.");
				}
				else
				{
					Log.Message("LWM: activating compatibility logic for Misc. Robots");
					list.Add(type);
				}
			}
			if (ModLister.HasActiveModWithName("Base Robots"))
			{
				Type type = Type.GetType("BaseRobot.ArcBaseRobot, BaseRobot");
				if (type == null)
				{
					Log.Error("LWM's Deep Storage tried to find the Type 'BaseRobot.ArcBaseRobot, BaseRobot', but failed even tho Base Robots is loaded.\nPlease let LWM know.");
				}
				else
				{
					Log.Message("LWM: activating compatibility logic for Base Robots");
					list.Add(type);
				}
			}
			if (ModLister.HasActiveModWithName("Project RimFactory Revived") || ModLister.HasActiveModWithName("Project RimFactory Lite"))
			{
				Type type = Type.GetType("ProjectRimFactory.Drones.Pawn_Drone, ProjectRimFactory");
				if (type == null)
				{
					Log.Error("LWM's Deep Storage tried to find the Type 'ProjectRimFactory.Drones.Pawn_Drone', but failed even tho PRF is loaded.\nPlease let LWM know.");
				}
				else
				{
					Log.Message("LWM: activating compatibility logic for Project RimFactory");
					list.Add(type);
				}
			}
			if (list.Count == 0)
			{
				return true;
			}
			DynamicMethod dynamicMethod = new DynamicMethod("Check if Pawn is a robot", typeof(bool), new Type[] { typeof(Pawn) });
			ILGenerator ilgenerator = dynamicMethod.GetILGenerator();
			Label label = ilgenerator.DefineLabel();
			foreach (Type type2 in list)
			{
				ilgenerator.Emit(OpCodes.Ldarg_0);
				ilgenerator.Emit(OpCodes.Isinst, type2);
				ilgenerator.Emit(OpCodes.Brtrue, label);
			}
			ilgenerator.Emit(OpCodes.Ldc_I4_0);
			ilgenerator.Emit(OpCodes.Ret);
			ilgenerator.MarkLabel(label);
			ilgenerator.Emit(OpCodes.Ldc_I4_1);
			ilgenerator.Emit(OpCodes.Ret);
			Patch_IsGoodStoreCell.specialTest = (Func<Pawn, bool>)dynamicMethod.CreateDelegate(typeof(Func<Pawn, bool>));
			return true;
		}

		// Token: 0x0600004B RID: 75 RVA: 0x00005E28 File Offset: 0x00004028
		private static void Postfix(ref bool __result, IntVec3 c, Map map, Pawn carrier)
		{
			if (!__result)
			{
				return;
			}
			if (((carrier != null) ? carrier.RaceProps : null) == null)
			{
				return;
			}
			if (carrier.RaceProps.intelligence >= Patch_IsGoodStoreCell.NecessaryIntelligenceToUseDeepStorage)
			{
				return;
			}
			if (Patch_IsGoodStoreCell.specialTest != null && Patch_IsGoodStoreCell.specialTest(carrier))
			{
				return;
			}
			if (Utils.CanStoreMoreThanOneThingAt(map, c))
			{
				__result = false;
			}
		}

		// Token: 0x04000037 RID: 55
		public static Intelligence NecessaryIntelligenceToUseDeepStorage = 1;

		// Token: 0x04000038 RID: 56
		private static Func<Pawn, bool> specialTest = null;
	}
}
