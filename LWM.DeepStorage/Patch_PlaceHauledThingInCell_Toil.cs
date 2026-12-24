using System;
using HarmonyLib;
using RimWorld;
using Verse;
using Verse.AI;

namespace LWM.DeepStorage
{
	// Token: 0x0200000B RID: 11
	[HarmonyPatch(typeof(Toils_Haul), "PlaceHauledThingInCell")]
	public static class Patch_PlaceHauledThingInCell_Toil
	{
		// Token: 0x0600003A RID: 58 RVA: 0x000050B8 File Offset: 0x000032B8
		public static void Postfix(Toil __result, TargetIndex cellInd)
		{
			Action placeStuff = __result.initAction;
			__result.initAction = delegate
			{
				Pawn actor = __result.actor;
				IntVec3 cell = actor.jobs.curJob.GetTarget(cellInd).Cell;
				if (actor.carryTracker.CarriedThing == null)
				{
					Pawn pawn = actor;
					Log.Error(((pawn != null) ? pawn.ToString() : null) + " tried to place hauled thing in cell but is not hauling anything?");
					return;
				}
				SlotGroup slotGroup = actor.Map.haulDestinationManager.SlotGroupAt(cell);
				if (((slotGroup != null) ? slotGroup.parent : null) is ThingWithComps)
				{
					ThingWithComps thingWithComps = (ThingWithComps)((slotGroup != null) ? slotGroup.parent : null);
					CompDeepStorage compDeepStorage;
					if ((compDeepStorage = ((thingWithComps != null) ? thingWithComps.GetComp<CompDeepStorage>() : null)) != null)
					{
						int timeStoringTakes = compDeepStorage.TimeStoringTakes(actor.Map, cell, actor);
						timeStoringTakes = (int)((float)timeStoringTakes * Settings.storingGlobalScale);
						if (timeStoringTakes <= 1 || !Settings.storingTakesTime)
						{
							if (placeStuff != null)
							{
								placeStuff();
							}
							return;
						}
						if (actor.jobs.curDriver.ticksLeftThisToil < 1)
						{
							actor.jobs.curDriver.ticksLeftThisToil = timeStoringTakes;
						}
						ToilEffects.WithProgressBar(__result, 2, () => 1f - (float)__result.actor.jobs.curDriver.ticksLeftThisToil / (float)timeStoringTakes, true, -0.5f, false);
						return;
					}
				}
				if (placeStuff != null)
				{
					placeStuff();
				}
			};
			__result.defaultCompleteMode = 3;
			__result.tickAction = delegate
			{
				if (__result.actor.jobs.curDriver.ticksLeftThisToil <= 1)
				{
					if (placeStuff != null)
					{
						placeStuff();
					}
					return;
				}
			};
			ToilFailConditions.FailOnBurningImmobile<Toil>(__result, 2);
		}
	}
}
