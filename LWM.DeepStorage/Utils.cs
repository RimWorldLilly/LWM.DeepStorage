using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using RimWorld;
using Verse;

namespace LWM.DeepStorage
{
	// Token: 0x0200000A RID: 10
	public class Utils
	{
		// Token: 0x06000031 RID: 49 RVA: 0x00004C20 File Offset: 0x00002E20
		[Conditional("DEBUG")]
		public static void Warn(Utils.DBF l, string s)
		{
			if (Utils.showDebug[(int)l])
			{
				Log.Warning(string.Concat(new string[]
				{
					"LWM.",
					l.ToString(),
					": ",
					Utils.queue,
					s
				}));
				Utils.queue = "";
			}
		}

		// Token: 0x06000032 RID: 50 RVA: 0x00004C7C File Offset: 0x00002E7C
		[Conditional("DEBUG")]
		public static void Err(Utils.DBF l, string s)
		{
			if (Utils.showDebug[(int)l])
			{
				Log.Error(string.Concat(new string[]
				{
					"LWM.",
					l.ToString(),
					": ",
					Utils.queue,
					s
				}));
				Utils.queue = "";
			}
		}

		// Token: 0x06000033 RID: 51 RVA: 0x00004CD8 File Offset: 0x00002ED8
		[Conditional("DEBUG")]
		public static void Mess(Utils.DBF l, string s)
		{
			if (Utils.showDebug[(int)l])
			{
				Log.Message(string.Concat(new string[]
				{
					"LWM.",
					l.ToString(),
					": ",
					Utils.queue,
					s
				}));
				Utils.queue = "";
			}
		}

		// Token: 0x06000034 RID: 52 RVA: 0x00004D34 File Offset: 0x00002F34
		[Conditional("DEBUG")]
		public static void MessQueue(Utils.DBF l, string s)
		{
			if (Utils.showDebug[(int)l])
			{
				Utils.queue += s;
			}
		}

		// Token: 0x06000035 RID: 53 RVA: 0x00004D50 File Offset: 0x00002F50
		public static bool CanStoreMoreThanOneThingAt(Map map, IntVec3 loc)
		{
			SlotGroup slotGroup = StoreUtility.GetSlotGroup(loc, map);
			return slotGroup != null && ((slotGroup != null) ? slotGroup.parent : null) is ThingWithComps && ThingCompUtility.TryGetComp<CompDeepStorage>(slotGroup.parent as ThingWithComps) != null;
		}

		// Token: 0x06000036 RID: 54 RVA: 0x00004D90 File Offset: 0x00002F90
		public static bool CanStoreMoreThanOneThingIn(SlotGroup slotGroup)
		{
			return slotGroup != null && slotGroup.parent is ThingWithComps && ThingCompUtility.TryGetComp<CompDeepStorage>(slotGroup.parent as ThingWithComps) != null;
		}

		// Token: 0x06000037 RID: 55 RVA: 0x00004DB8 File Offset: 0x00002FB8
		public static void TidyStacksOf(Thing thing)
		{
			if (thing == null || !thing.Spawned || thing.Destroyed || thing.Map == null || thing.Position == IntVec3.Invalid)
			{
				return;
			}
			int stackLimit = thing.def.stackLimit;
			if (stackLimit <= 1)
			{
				return;
			}
			List<Thing> list = (from t in thing.Map.thingGrid.ThingsAt(thing.Position)
				where t.def == thing.def
				select t).ToList<Thing>();
			int i = 0;
			int j = 0;
			while (j < list.Count)
			{
				if (list[j] != null && !list[j].Destroyed)
				{
					if (list[j].stackCount != stackLimit)
					{
						if (list[j].stackCount > stackLimit)
						{
							Log.Warning(string.Concat(new string[]
							{
								"LWM.DeepStorage found ",
								list[j].stackCount.ToString(),
								" of ",
								list[j].ToString(),
								" when the stackLimit is ",
								stackLimit.ToString(),
								". This should never happen?"
							}));
							i = list[j].stackCount - stackLimit;
							list[j].stackCount = stackLimit;
						}
						else
						{
							if (i > 0)
							{
								int num = Math.Min(stackLimit - list[j].stackCount, i);
								list[j].stackCount += num;
								i -= num;
								if (list[j].stackCount == stackLimit)
								{
									goto IL_0271;
								}
							}
							for (int k = list.Count - 1; k > j; k--)
							{
								if (list[k] != null)
								{
									if (list[k].stackCount > stackLimit - list[j].stackCount)
									{
										int num2 = stackLimit - list[j].stackCount;
										list[j].stackCount = stackLimit;
										list[k].stackCount -= num2;
										break;
									}
									list[j].TryAbsorbStack(list[k], true);
									if (list[j].stackCount >= stackLimit)
									{
										break;
									}
								}
							}
							if (list[j].stackCount < stackLimit)
							{
								break;
							}
						}
					}
					IL_0271:
					j++;
					continue;
				}
				IL_02C2:
				while (i > 0)
				{
					int num3 = Math.Min(stackLimit, i);
					i -= num3;
					GenSpawn.Spawn(thing.def, thing.Position, thing.Map, 0).stackCount = num3;
				}
				return;
			}
			goto IL_02C2;
		}

		// Token: 0x04000029 RID: 41
		public static bool[] showDebug = new bool[]
		{
			true, false, false, false, false, false, false, false, false, false,
			false, false, true, true
		};

		// Token: 0x0400002A RID: 42
		private static string queue = "";

		// Token: 0x0400002B RID: 43
		public static HashSet<Thing> TopThingInDeepStorage = new HashSet<Thing>();

		// Token: 0x02000048 RID: 72
		public enum DBF
		{
			// Token: 0x040000AE RID: 174
			Testing,
			// Token: 0x040000AF RID: 175
			NoStorageBlockerseIn,
			// Token: 0x040000B0 RID: 176
			HaulToCellStorageJob,
			// Token: 0x040000B1 RID: 177
			TryPlaceDirect,
			// Token: 0x040000B2 RID: 178
			Spawn,
			// Token: 0x040000B3 RID: 179
			TidyStacksOf,
			// Token: 0x040000B4 RID: 180
			Deep_Storage_Job,
			// Token: 0x040000B5 RID: 181
			PlaceHauledThingInCell,
			// Token: 0x040000B6 RID: 182
			ShouldRemoveFromStorage,
			// Token: 0x040000B7 RID: 183
			CheckCapacity,
			// Token: 0x040000B8 RID: 184
			RightClickMenu,
			// Token: 0x040000B9 RID: 185
			StorageGroup,
			// Token: 0x040000BA RID: 186
			Settings,
			// Token: 0x040000BB RID: 187
			Cache
		}
	}
}
