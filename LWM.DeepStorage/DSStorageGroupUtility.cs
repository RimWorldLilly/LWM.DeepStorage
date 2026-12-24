using System;
using System.Collections.Generic;
using System.Linq;
using RimWorld;
using Verse;

namespace LWM.DeepStorage
{
	// Token: 0x02000036 RID: 54
	public static class DSStorageGroupUtility
	{
		// Token: 0x060000C4 RID: 196 RVA: 0x0000A308 File Offset: 0x00008508
		public static IEnumerable<Gizmo> GetDSStorageGizmos()
		{
			return new DSStorageGroupUtility.<GetDSStorageGizmos>d__0(-2);
		}

		// Token: 0x060000C5 RID: 197 RVA: 0x0000A311 File Offset: 0x00008511
		private static bool IsValidDSStorageThing(Thing thing)
		{
			return thing is ThingWithComps && DSStorageGroupUtility.GetOrTryMakeCompFrom(thing as ThingWithComps) != null;
		}

		// Token: 0x060000C6 RID: 198 RVA: 0x0000A32C File Offset: 0x0000852C
		public static CompDeepStorage GetOrTryMakeCompFromGroupMember(IStorageGroupMember sgm)
		{
			ThingWithComps thingWithComps = sgm as ThingWithComps;
			if (thingWithComps == null)
			{
				return null;
			}
			return DSStorageGroupUtility.GetOrTryMakeCompFrom(thingWithComps);
		}

		// Token: 0x060000C7 RID: 199 RVA: 0x0000A34C File Offset: 0x0000854C
		public static CompDeepStorage GetOrTryMakeCompFrom(ThingWithComps thing)
		{
			if (thing is Building_Storage)
			{
				return (thing as Building_Storage).GetComp<CompDeepStorage>();
			}
			if (!thing.Spawned)
			{
				return null;
			}
			CompDeepStorage compDeepStorage = GenCollection.TryGetValue<ThingWithComps, CompDeepStorage>(thing.Map.GetComponent<MapComponentDS>().settingsForBlueprintsAndFrames, thing, null);
			if (compDeepStorage != null)
			{
				return compDeepStorage;
			}
			Blueprint_Storage blueprint_Storage = thing as Blueprint_Storage;
			Properties properties;
			if (blueprint_Storage == null)
			{
				properties = null;
			}
			else
			{
				ThingDef buildDef = blueprint_Storage.BuildDef;
				if (buildDef == null)
				{
					properties = null;
				}
				else
				{
					List<CompProperties> comps = buildDef.comps;
					properties = ((comps != null) ? comps.OfType<Properties>().FirstOrDefault<Properties>() : null);
				}
			}
			Properties properties2 = properties;
			if (properties2 == null)
			{
				Frame frame = thing as Frame;
				ThingDef thingDef = ((frame != null) ? frame.def.entityDefToBuild : null) as ThingDef;
				Properties properties3;
				if (thingDef == null)
				{
					properties3 = null;
				}
				else
				{
					List<CompProperties> comps2 = thingDef.comps;
					if (comps2 == null)
					{
						properties3 = null;
					}
					else
					{
						IEnumerable<Properties> enumerable = comps2.OfType<Properties>();
						properties3 = ((enumerable != null) ? enumerable.FirstOrDefault<Properties>() : null);
					}
				}
				properties2 = properties3;
			}
			if (properties2 != null)
			{
				compDeepStorage = new CompDeepStorage();
				compDeepStorage.Initialize(properties2);
				compDeepStorage.parent = thing;
				thing.Map.GetComponent<MapComponentDS>().settingsForBlueprintsAndFrames[thing] = compDeepStorage;
				return compDeepStorage;
			}
			return null;
		}

		// Token: 0x060000C8 RID: 200 RVA: 0x0000A43C File Offset: 0x0000863C
		private static StorageGroup GetSTorageGroupFor(Thing t)
		{
			IStorageGroupMember storageGroupMember = t as IStorageGroupMember;
			if (storageGroupMember != null)
			{
				return storageGroupMember.Group;
			}
			Frame frame = t as Frame;
			if (frame == null)
			{
				return null;
			}
			return frame.storageGroup;
		}

		// Token: 0x060000C9 RID: 201 RVA: 0x0000A46B File Offset: 0x0000866B
		public static IEnumerable<CompDeepStorage> GetDSCompsPossiblyInGroupFrom(ThingWithComps parent)
		{
			DSStorageGroupUtility.<GetDSCompsPossiblyInGroupFrom>d__5 <GetDSCompsPossiblyInGroupFrom>d__ = new DSStorageGroupUtility.<GetDSCompsPossiblyInGroupFrom>d__5(-2);
			<GetDSCompsPossiblyInGroupFrom>d__.<>3__parent = parent;
			return <GetDSCompsPossiblyInGroupFrom>d__;
		}

		// Token: 0x060000CA RID: 202 RVA: 0x0000A47B File Offset: 0x0000867B
		public static IEnumerable<CompDeepStorage> GetDSCompsFromGroup(StorageGroup group)
		{
			DSStorageGroupUtility.<GetDSCompsFromGroup>d__6 <GetDSCompsFromGroup>d__ = new DSStorageGroupUtility.<GetDSCompsFromGroup>d__6(-2);
			<GetDSCompsFromGroup>d__.<>3__group = group;
			return <GetDSCompsFromGroup>d__;
		}

		// Token: 0x060000CB RID: 203 RVA: 0x0000A48C File Offset: 0x0000868C
		public static CompDeepStorage GetCompFor(IStorageGroupMember m)
		{
			Blueprint_Storage blueprint_Storage = m as Blueprint_Storage;
			if (blueprint_Storage != null)
			{
				return GenCollection.TryGetValue<ThingWithComps, CompDeepStorage>(blueprint_Storage.Map.GetComponent<MapComponentDS>().settingsForBlueprintsAndFrames, blueprint_Storage, null);
			}
			Frame frame = m as Frame;
			if (frame != null)
			{
				return GenCollection.TryGetValue<ThingWithComps, CompDeepStorage>(frame.Map.GetComponent<MapComponentDS>().settingsForBlueprintsAndFrames, frame, null);
			}
			ThingWithComps thingWithComps = m as ThingWithComps;
			if (thingWithComps == null)
			{
				return null;
			}
			return ThingCompUtility.TryGetComp<CompDeepStorage>(thingWithComps);
		}

		// Token: 0x060000CC RID: 204 RVA: 0x0000A4F0 File Offset: 0x000086F0
		public static string GetDefaultLabelFor(ThingWithComps thing)
		{
			Blueprint_Storage blueprint_Storage = thing as Blueprint_Storage;
			if (blueprint_Storage != null)
			{
				return blueprint_Storage.BuildDef.label;
			}
			Frame frame = thing as Frame;
			if (frame != null)
			{
				return frame.LabelEntityToBuild;
			}
			return thing.def.label;
		}
	}
}
