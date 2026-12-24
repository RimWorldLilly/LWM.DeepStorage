using System;
using System.Collections.Generic;
using System.Reflection;
using IHoldMultipleThings;
using RimWorld;
using UnityEngine;
using Verse;

namespace LWM.DeepStorage
{
	// Token: 0x0200001F RID: 31
	internal static class Patch_FloatMenuMakerMap
	{
		// Token: 0x06000071 RID: 113 RVA: 0x00007654 File Offset: 0x00005854
		public static bool Prepare()
		{
			return ModLister.GetActiveModWithIdentifier("netrve.dsgui", false) == null;
		}

		// Token: 0x06000072 RID: 114 RVA: 0x00007668 File Offset: 0x00005868
		public static bool Prefix(Vector3 clickPosition, IntVec3 c, Pawn pawn, List<FloatMenuOption> opts, bool runningAJGWO, bool drafted)
		{
			if (runningAJGWO)
			{
				return true;
			}
			if (Patch_FloatMenuMakerMap.failsafe++ > 500)
			{
				Patch_FloatMenuMakerMap.runningPatchLogic = false;
			}
			if (Patch_FloatMenuMakerMap.runningPatchLogic)
			{
				return true;
			}
			if (!runningAJGWO)
			{
				Patch_FloatMenuMakerMap.clickPos = clickPosition;
				c = IntVec3.FromVector3(Patch_FloatMenuMakerMap.clickPos);
			}
			SlotGroup slotGroup = StoreUtility.GetSlotGroup(c, pawn.Map);
			ThingWithComps thingWithComps = ((slotGroup != null) ? slotGroup.parent : null) as ThingWithComps;
			bool flag;
			if (thingWithComps == null)
			{
				flag = null != null;
			}
			else
			{
				flag = GenCollection.FirstOrDefault<ThingComp>(thingWithComps.AllComps, (ThingComp x) => x is global::IHoldMultipleThings.IHoldMultipleThings) != null;
			}
			if (!flag)
			{
				return true;
			}
			Patch_FloatMenuMakerMap.failsafe = 0;
			Patch_FloatMenuMakerMap.runningPatchLogic = true;
			List<Thing> thingList = GridsUtility.GetThingList(c, pawn.Map);
			List<Thing> list = new List<Thing>(thingList);
			thingList.Clear();
			Dictionary<Thing, IntVec3> dictionary = new Dictionary<Thing, IntVec3>();
			TargetingParameters targetingParameters = new TargetingParameters();
			targetingParameters.canTargetBuildings = false;
			targetingParameters.canTargetItems = false;
			targetingParameters.canTargetFires = true;
			targetingParameters.canTargetPawns = true;
			targetingParameters.canTargetSelf = true;
			foreach (LocalTargetInfo localTargetInfo in GenUI.TargetsAt(Patch_FloatMenuMakerMap.clickPos, targetingParameters, false, null))
			{
				if (localTargetInfo.Thing == null)
				{
					Log.Warning("LWM.DeepStorage: got null target but should only have things?");
				}
				else
				{
					dictionary.Add(localTargetInfo.Thing, localTargetInfo.Thing.Position);
					Patch_FloatMenuMakerMap.SetPosition(localTargetInfo.Thing, IntVec3.Invalid);
				}
			}
			object[] array;
			if (runningAJGWO)
			{
				array = new object[] { c, pawn, opts, drafted };
			}
			else
			{
				array = new object[]
				{
					Patch_FloatMenuMakerMap.clickPos,
					pawn,
					opts
				};
			}
			foreach (KeyValuePair<Thing, IntVec3> keyValuePair in dictionary)
			{
				Patch_FloatMenuMakerMap.SetPosition(keyValuePair.Key, keyValuePair.Value);
				if (runningAJGWO)
				{
					Patch_FloatMenuMakerMap.AJGWO.Invoke(null, array);
				}
				else
				{
					Patch_FloatMenuMakerMap.AHlO.Invoke(null, array);
				}
				Patch_FloatMenuMakerMap.SetPosition(keyValuePair.Key, IntVec3.Invalid);
			}
			foreach (Thing thing in list)
			{
				thingList.Add(thing);
				Patch_FloatMenuMakerMap.AHlO.Invoke(null, array);
				thingList.Remove(thing);
			}
			thingList.Clear();
			foreach (Thing thing2 in list)
			{
				thingList.Add(thing2);
			}
			foreach (KeyValuePair<Thing, IntVec3> keyValuePair2 in dictionary)
			{
				Patch_FloatMenuMakerMap.SetPosition(keyValuePair2.Key, keyValuePair2.Value);
			}
			Patch_FloatMenuMakerMap.runningPatchLogic = false;
			Patch_FloatMenuMakerMap.realList.Clear();
			foreach (FloatMenuOption floatMenuOption in opts)
			{
				Patch_FloatMenuMakerMap.realList.Add(floatMenuOption);
			}
			return false;
		}

		// Token: 0x06000073 RID: 115 RVA: 0x000079E0 File Offset: 0x00005BE0
		public static void Postfix(List<FloatMenuOption> opts)
		{
			if (Patch_FloatMenuMakerMap.runningPatchLogic)
			{
				return;
			}
			if (Patch_FloatMenuMakerMap.realList.Count == 0)
			{
				return;
			}
			opts.Clear();
			foreach (FloatMenuOption floatMenuOption in Patch_FloatMenuMakerMap.realList)
			{
				opts.Add(floatMenuOption);
			}
			Patch_FloatMenuMakerMap.realList.Clear();
		}

		// Token: 0x06000074 RID: 116 RVA: 0x00007A58 File Offset: 0x00005C58
		public static void SetPosition(Thing t, IntVec3 p)
		{
			Patch_FloatMenuMakerMap.fieldPosition.SetValue(t, p);
		}

		// Token: 0x04000048 RID: 72
		private static bool runningPatchLogic = false;

		// Token: 0x04000049 RID: 73
		private static List<FloatMenuOption> realList = new List<FloatMenuOption>();

		// Token: 0x0400004A RID: 74
		private static int failsafe = 0;

		// Token: 0x0400004B RID: 75
		private static Vector3 clickPos;

		// Token: 0x0400004C RID: 76
		private static MethodInfo AHlO = typeof(FloatMenuMakerMap).GetMethod("AddHumanlikeOrders", BindingFlags.Static | BindingFlags.NonPublic);

		// Token: 0x0400004D RID: 77
		public static MethodInfo AJGWO = typeof(FloatMenuMakerMap).GetMethod("AddJobGiverWorkOrders", BindingFlags.Static | BindingFlags.NonPublic);

		// Token: 0x0400004E RID: 78
		private static FieldInfo fieldPosition = typeof(Thing).GetField("positionInt", BindingFlags.Instance | BindingFlags.NonPublic | BindingFlags.GetField | BindingFlags.SetField);
	}
}
