using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Reflection.Emit;
using HarmonyLib;
using RimWorld;
using UnityEngine;
using Verse;

namespace LWM.DeepStorage
{
	// Token: 0x0200001E RID: 30
	internal static class Patch_AddHumanlikeOrders
	{
		// Token: 0x06000065 RID: 101 RVA: 0x00006FF8 File Offset: 0x000051F8
		private static bool Prepare(Harmony instance)
		{
			if (ModLister.GetActiveModWithIdentifier("netrve.dsgui", false) != null)
			{
				return false;
			}
			DynamicMethod dynamicMethod = new DynamicMethod("directly set thing's positionInt", null, new Type[]
			{
				typeof(Thing),
				typeof(IntVec3)
			}, true);
			ILGenerator ilgenerator = dynamicMethod.GetILGenerator();
			ilgenerator.Emit(OpCodes.Ldarg_0);
			ilgenerator.Emit(OpCodes.Ldarg_1);
			ilgenerator.Emit(OpCodes.Stfld, typeof(Thing).GetField("positionInt", BindingFlags.Instance | BindingFlags.NonPublic | BindingFlags.GetField | BindingFlags.SetField));
			ilgenerator.Emit(OpCodes.Ret);
			Patch_AddHumanlikeOrders.SetPosition = (Action<Thing, IntVec3>)dynamicMethod.CreateDelegate(typeof(Action<, >).MakeGenericType(new Type[]
			{
				typeof(Thing),
				typeof(IntVec3)
			}));
			DynamicMethod dynamicMethod2 = new DynamicMethod("directly call AddHumanlikeOrders", null, new Type[]
			{
				typeof(Vector3),
				typeof(Pawn),
				typeof(List<FloatMenuOption>)
			}, true);
			ILGenerator ilgenerator2 = dynamicMethod2.GetILGenerator();
			ilgenerator2.Emit(OpCodes.Ldarg_0);
			ilgenerator2.Emit(OpCodes.Ldarg_1);
			ilgenerator2.Emit(OpCodes.Ldarg_2);
			ilgenerator2.Emit(OpCodes.Call, typeof(FloatMenuMakerMap).GetMethod("AddHumanlikeOrders", BindingFlags.Static | BindingFlags.NonPublic));
			ilgenerator2.Emit(OpCodes.Ret);
			Patch_AddHumanlikeOrders.AHlO = (Action<Vector3, Pawn, List<FloatMenuOption>>)dynamicMethod2.CreateDelegate(typeof(Action<, , >).MakeGenericType(new Type[]
			{
				typeof(Vector3),
				typeof(Pawn),
				typeof(List<FloatMenuOption>)
			}));
			return true;
		}

		// Token: 0x06000066 RID: 102 RVA: 0x000071A0 File Offset: 0x000053A0
		[HarmonyPriority(800)]
		public static bool Prefix(Vector3 clickPos, Pawn pawn, List<FloatMenuOption> opts)
		{
			if (!Settings.useDeepStorageRightClickLogic)
			{
				return true;
			}
			if (Patch_AddHumanlikeOrders.runVanillaAHlO)
			{
				return true;
			}
			IntVec3 intVec = IntVec3.FromVector3(clickPos);
			if (!Utils.CanStoreMoreThanOneThingAt(pawn.Map, intVec))
			{
				return true;
			}
			List<FloatMenuOption> list = new List<FloatMenuOption>();
			Patch_AddHumanlikeOrders.thingsInRealmOfFaerie.Clear();
			if (Patch_AddHumanlikeOrders.mapOfCachedThingGrid != pawn.Map)
			{
				Patch_AddHumanlikeOrders.mapOfCachedThingGrid = pawn.Map;
				Patch_AddHumanlikeOrders.cachedThingGridThingList = (List<Thing>[])Patch_AddHumanlikeOrders.thingGridThingList.GetValue(pawn.Map.thingGrid);
			}
			int num = pawn.Map.cellIndices.CellToIndex(intVec);
			List<Thing> list2 = Patch_AddHumanlikeOrders.cachedThingGridThingList[num];
			Patch_AddHumanlikeOrders.cachedThingGridThingList[num] = Patch_AddHumanlikeOrders.tmpEmpty;
			Patch_AddHumanlikeOrders.runVanillaAHlO = true;
			Patch_AddHumanlikeOrders.AHlO(clickPos, pawn, list);
			Patch_AddHumanlikeOrders.runVanillaAHlO = false;
			Patch_AddHumanlikeOrders.cachedThingGridThingList[num] = list2;
			List<Thing> list3 = StoreUtility.GetSlotGroup(intVec, pawn.Map).HeldThings.OrderBy<Thing, string>((Thing t) => t.LabelCap).ToList<Thing>();
			for (int i = 0; i < list3.Count; i++)
			{
				Thing thing = list3[i];
				Patch_AddHumanlikeOrders.GeneratePawnOptionsFor(pawn, thing, list);
			}
			Patch_AddHumanlikeOrders.listOfOptionsWeFilled = list;
			return false;
		}

		// Token: 0x06000067 RID: 103 RVA: 0x000072D1 File Offset: 0x000054D1
		[HarmonyPriority(0)]
		private static void Postfix(List<FloatMenuOption> opts)
		{
			if (!Settings.useDeepStorageRightClickLogic)
			{
				Patch_FloatMenuMakerMap.Postfix(opts);
				return;
			}
			if (Patch_AddHumanlikeOrders.listOfOptionsWeFilled != null)
			{
				opts.Clear();
				opts.AddRange(Patch_AddHumanlikeOrders.listOfOptionsWeFilled);
				Patch_AddHumanlikeOrders.listOfOptionsWeFilled = null;
			}
		}

		// Token: 0x06000068 RID: 104 RVA: 0x00007300 File Offset: 0x00005500
		private static FloatMenuOption MakeMenuOptionFor(Pawn p, Thing t, int count)
		{
			return new FloatMenuOption((count > 1) ? (count.ToString() + " x " + t.Label) : t.Label, delegate
			{
				FloatMenu floatMenuFor = Patch_AddHumanlikeOrders.GetFloatMenuFor(p, t);
				if (floatMenuFor != null)
				{
					Find.WindowStack.Add(floatMenuFor);
				}
			}, t.def, null, false, 4, null, null, 0f, null, null, true, 0, null);
		}

		// Token: 0x06000069 RID: 105 RVA: 0x00007381 File Offset: 0x00005581
		private static FloatMenu GetFloatMenuFor(Pawn p, Thing t)
		{
			List<FloatMenuOption> list = new List<FloatMenuOption>();
			Patch_AddHumanlikeOrders.GeneratePawnOptionsFor(p, t, new List<FloatMenuOption>());
			return new FloatMenu(list);
		}

		// Token: 0x0600006A RID: 106 RVA: 0x0000739C File Offset: 0x0000559C
		private static void GeneratePawnOptionsFor(Pawn p, Thing t, List<FloatMenuOption> opts)
		{
			if (!t.Spawned)
			{
				return;
			}
			Map map = p.Map;
			int num = map.cellIndices.CellToIndex(t.Position);
			if (Patch_AddHumanlikeOrders.mapOfCachedThingGrid != map)
			{
				Patch_AddHumanlikeOrders.mapOfCachedThingGrid = map;
				Patch_AddHumanlikeOrders.cachedThingGridThingList = (List<Thing>[])Patch_AddHumanlikeOrders.thingGridThingList.GetValue(map.thingGrid);
			}
			List<Thing> list = Patch_AddHumanlikeOrders.cachedThingGridThingList[num];
			Patch_AddHumanlikeOrders.cachedThingGridThingList[num] = Patch_AddHumanlikeOrders.tmpEmpty;
			Patch_AddHumanlikeOrders.tmpEmpty.Add(t);
			Vector3 vector = t.Position.ToVector3();
			foreach (Thing thing in GenUI.ThingsUnderMouse(vector, 0.8f, new TargetingParameters
			{
				canTargetBuildings = true,
				canTargetItems = false,
				canTargetFires = true,
				canTargetPawns = true,
				canTargetSelf = true
			}, null))
			{
				Thing thing2 = thing.Thing;
				if (thing2 != null)
				{
				}
			}
			Patch_AddHumanlikeOrders.runVanillaAHlO = true;
			Patch_AddHumanlikeOrders.blockAHlONonItems = true;
			Patch_AddHumanlikeOrders.AHlO(vector, p, opts);
			Patch_AddHumanlikeOrders.blockAHlONonItems = false;
			Patch_AddHumanlikeOrders.runVanillaAHlO = false;
			Patch_AddHumanlikeOrders.ReturnThingsFromFaerie();
			Patch_AddHumanlikeOrders.cachedThingGridThingList[num] = list;
			Patch_AddHumanlikeOrders.tmpEmpty.Clear();
		}

		// Token: 0x0600006B RID: 107 RVA: 0x000074F0 File Offset: 0x000056F0
		[HarmonyPriority(0)]
		public static void PostfixXXX(List<FloatMenuOption> opts)
		{
			Patch_FloatMenuMakerMap.Postfix(opts);
		}

		// Token: 0x0600006C RID: 108 RVA: 0x000074F8 File Offset: 0x000056F8
		public static void SendToFaerie(Thing t)
		{
			Patch_AddHumanlikeOrders.thingsInRealmOfFaerie[t] = t.Position;
			Patch_AddHumanlikeOrders.SetPosition(t, IntVec3.Invalid);
		}

		// Token: 0x0600006D RID: 109 RVA: 0x0000751C File Offset: 0x0000571C
		public static void ReturnThingsFromFaerie()
		{
			foreach (KeyValuePair<Thing, IntVec3> keyValuePair in Patch_AddHumanlikeOrders.thingsInRealmOfFaerie)
			{
				Patch_AddHumanlikeOrders.SetPosition(keyValuePair.Key, keyValuePair.Value);
			}
		}

		// Token: 0x0600006E RID: 110 RVA: 0x00007580 File Offset: 0x00005780
		private static IEnumerable<CodeInstruction> Transpiler(IEnumerable<CodeInstruction> instructions)
		{
			Patch_AddHumanlikeOrders.<Transpiler>d__19 <Transpiler>d__ = new Patch_AddHumanlikeOrders.<Transpiler>d__19(-2);
			<Transpiler>d__.<>3__instructions = instructions;
			return <Transpiler>d__;
		}

		// Token: 0x0600006F RID: 111 RVA: 0x00007590 File Offset: 0x00005790
		public static IEnumerable<LocalTargetInfo> OurTargetsAt(Vector3 clickPos, TargetingParameters clickParams, bool thingsOnly = false, ITargetingSource source = null)
		{
			if (Patch_AddHumanlikeOrders.blockAHlONonItems)
			{
				return Enumerable.Empty<LocalTargetInfo>();
			}
			return GenUI.TargetsAt(clickPos, clickParams, thingsOnly, source);
		}

		// Token: 0x0400003B RID: 59
		public static bool runVanillaAHlO = false;

		// Token: 0x0400003C RID: 60
		public static bool blockAHlONonItems = false;

		// Token: 0x0400003D RID: 61
		private static List<FloatMenuOption> listOfOptionsWeFilled = null;

		// Token: 0x0400003E RID: 62
		public static Dictionary<Thing, IntVec3> thingsInRealmOfFaerie = new Dictionary<Thing, IntVec3>();

		// Token: 0x0400003F RID: 63
		public static Action<Thing, IntVec3> SetPosition;

		// Token: 0x04000040 RID: 64
		public static Action<Vector3, Pawn, List<FloatMenuOption>> AHlO;

		// Token: 0x04000041 RID: 65
		private static readonly FieldInfo thingGridThingList = AccessTools.Field(typeof(ThingGrid), "thingGrid");

		// Token: 0x04000042 RID: 66
		private static List<Thing>[] cachedThingGridThingList = null;

		// Token: 0x04000043 RID: 67
		private static Map mapOfCachedThingGrid = null;

		// Token: 0x04000044 RID: 68
		private static List<Thing> tmpEmpty = new List<Thing>();

		// Token: 0x04000045 RID: 69
		private static MethodInfo AHlO_old = typeof(FloatMenuMakerMap).GetMethod("AddHumanlikeOrders", BindingFlags.Static | BindingFlags.NonPublic);

		// Token: 0x04000046 RID: 70
		public static MethodInfo AJGWO = typeof(FloatMenuMakerMap).GetMethod("AddJobGiverWorkOrders", BindingFlags.Static | BindingFlags.NonPublic);

		// Token: 0x04000047 RID: 71
		private static FieldInfo fieldPosition = typeof(Thing).GetField("positionInt", BindingFlags.Instance | BindingFlags.NonPublic | BindingFlags.GetField | BindingFlags.SetField);
	}
}
