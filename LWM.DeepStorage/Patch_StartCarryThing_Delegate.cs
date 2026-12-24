using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using HarmonyLib;
using RimWorld;
using UnityEngine;
using Verse;
using Verse.AI;

namespace LWM.DeepStorage
{
	// Token: 0x02000012 RID: 18
	public static class Patch_StartCarryThing_Delegate
	{
		// Token: 0x0600004E RID: 78 RVA: 0x00005E8C File Offset: 0x0000408C
		private static MethodBase TargetMethod()
		{
			Patch_StartCarryThing_Delegate.predicateClass = typeof(Toils_Haul).GetNestedTypes(AccessTools.all).FirstOrDefault<Type>((Type t) => t.FullName.Contains("c__DisplayClass1_0"));
			if (Patch_StartCarryThing_Delegate.predicateClass == null)
			{
				Log.Error("LWM.Deep_Storage: Could not find Verse.AI.Toils_Haul:c__AnonStorey0");
				return null;
			}
			MethodInfo methodInfo = Patch_StartCarryThing_Delegate.predicateClass.GetMethods(AccessTools.all).FirstOrDefault<MethodInfo>((MethodInfo t) => t.Name.Contains("b__0"));
			if (methodInfo == null)
			{
				Log.Error("LWM.Deep_Storage: Could not find Verse.AI.Toils_Haul:c__AnonStorey0<>m__0");
			}
			return methodInfo;
		}

		// Token: 0x0600004F RID: 79 RVA: 0x00005F35 File Offset: 0x00004135
		private static IEnumerable<CodeInstruction> Transpiler(IEnumerable<CodeInstruction> instructions)
		{
			Patch_StartCarryThing_Delegate.<Transpiler>d__2 <Transpiler>d__ = new Patch_StartCarryThing_Delegate.<Transpiler>d__2(-2);
			<Transpiler>d__.<>3__instructions = instructions;
			return <Transpiler>d__;
		}

		// Token: 0x06000050 RID: 80 RVA: 0x00005F48 File Offset: 0x00004148
		public static void FillThisStackIfAble(Toil toil, Thing thing, int carryCapacity)
		{
			Patch_StartCarryThing_Delegate.tmpThing = null;
			int num = Mathf.Min(carryCapacity, toil.actor.jobs.curJob.count);
			if (thing.stackCount >= num)
			{
				return;
			}
			SlotGroup slotGroup = thing.Map.haulDestinationManager.SlotGroupAt(thing.Position);
			if (slotGroup == null || !(((slotGroup != null) ? slotGroup.parent : null) is ThingWithComps) || ThingCompUtility.TryGetComp<CompDeepStorage>((ThingWithComps)slotGroup.parent) == null)
			{
				return;
			}
			Patch_StartCarryThing_Delegate.tmpThing = thing;
			Map map = thing.Map;
			IntVec3 position = thing.Position;
			List<Thing> list = map.thingGrid.ThingsListAt(position);
			for (int i = 0; i < list.Count; i++)
			{
				Thing thing2 = list[i];
				if (thing2 != thing && thing2.CanStackWith(thing))
				{
					if (thing2.stackCount > num - thing.stackCount)
					{
						thing2.stackCount -= num - thing.stackCount;
						thing.stackCount = num;
						return;
					}
					thing.TryAbsorbStack(thing2, false);
					if (thing.stackCount >= num)
					{
						return;
					}
				}
			}
		}

		// Token: 0x06000051 RID: 81 RVA: 0x00006051 File Offset: 0x00004251
		public static void CleanUpStacks()
		{
			if (Patch_StartCarryThing_Delegate.tmpThing == null)
			{
				return;
			}
			Utils.TidyStacksOf(Patch_StartCarryThing_Delegate.tmpThing);
		}

		// Token: 0x04000039 RID: 57
		public static Type predicateClass;

		// Token: 0x0400003A RID: 58
		public static Thing tmpThing;
	}
}
