using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using HarmonyLib;
using RimWorld;
using Verse;

namespace LWM.DeepStorage
{
	// Token: 0x02000024 RID: 36
	[StaticConstructorOnStartup]
	public static class ModInit
	{
		// Token: 0x06000099 RID: 153 RVA: 0x00009000 File Offset: 0x00007200
		static ModInit()
		{
			if (ModsConfig.ActiveModsInLoadOrder.Any<ModMetaData>((ModMetaData m) => m.PackageId == "rimfridge.kv.rw"))
			{
				try
				{
					bool useBoringOldStackingGraphic = Settings.useBoringOldStackingGraphic;
					Type type = GenCollection.FirstOrDefault<Type>(GenTypes.AllTypes, (Type t) => t.FullName == "RimFridge.Settings");
					if (type != null)
					{
						FieldInfo field = type.GetField("uglyStackAppearance", BindingFlags.Static | BindingFlags.Public);
						if (field != null)
						{
							field.SetValue(null, useBoringOldStackingGraphic);
							Log.Message("LWM.DeepStorage: Set RimFridge uglyStackAppearance = " + useBoringOldStackingGraphic.ToString());
							Type type2 = GenCollection.FirstOrDefault<Type>(GenTypes.AllTypes, (Type t) => t.FullName == "RimFridge.SettingsController");
							if (type2 != null)
							{
								Mod mod = LoadedModManager.ModHandles.FirstOrDefault<Mod>((Mod m) => m.GetType().FullName == "RimFridge.SettingsController");
								if (mod != null)
								{
									type2.GetMethod("WriteSettings").Invoke(mod, null);
								}
							}
							if (useBoringOldStackingGraphic)
							{
								Messages.Message("Automatically enabled 'Ugly stack appearance' in RimFridge for compatibility.", MessageTypeDefOf.CautionInput, false);
							}
						}
					}
				}
				catch (Exception)
				{
				}
			}
			Log.Message("LWM.DeepStorage: \ud83d\udc3e Init starting for RimWorld 1.5+ build!");
			ModInit.RemoveAnyMultipleCompProps();
			Log.Message("LWM.DeepStorage: Finished removing multiple comp props.");
			Settings.DefsLoaded();
			Log.Message("LWM.DeepStorage: Settings defs loaded.");
			if (ModLister.GetActiveModWithIdentifier("rwmt.Multiplayer", false) != null)
			{
				Settings.multiplayerIsActive = true;
				Log.Message("LWM.DeepStorage: Multiplayer detected!");
			}
			else
			{
				Log.Message("LWM.DeepStorage: Multiplayer not detected.");
			}
			new Harmony("net.littlewhitemouse.LWM.DeepStorage").PatchAll();
			Log.Message("LWM.DeepStorage: ✅ Harmony patches applied.");
		}

		// Token: 0x0600009A RID: 154 RVA: 0x00009180 File Offset: 0x00007380
		public static void RemoveAnyMultipleCompProps()
		{
			int num = 0;
			foreach (ThingDef thingDef in DefDatabase<ThingDef>.AllDefs)
			{
				if (typeof(Building_Storage).IsAssignableFrom(thingDef.thingClass))
				{
					List<CompProperties> comps = thingDef.comps;
					for (int i = comps.Count - 1; i >= 0; i--)
					{
						if (comps[i] is Properties && i > 0)
						{
							for (i--; i >= 0; i--)
							{
								if (comps[i] is Properties)
								{
									comps.RemoveAt(i);
								}
							}
							break;
						}
					}
					num++;
				}
			}
			Log.Message(string.Format("LWM.DeepStorage: Checked {0} Building_Storage ThingDefs for duplicate comp props.", num));
		}
	}
}
