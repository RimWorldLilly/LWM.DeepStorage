using System;
using System.Collections.Generic;
using System.Linq;
using Verse;

namespace LWM.DeepStorage
{
	// Token: 0x02000007 RID: 7
	public class DefChangeTracker
	{
		// Token: 0x17000005 RID: 5
		// (get) Token: 0x0600001D RID: 29 RVA: 0x000045D4 File Offset: 0x000027D4
		public bool HasAnyDefaultValues
		{
			get
			{
				return DefChangeTracker.defaultDefValues.Count > 0;
			}
		}

		// Token: 0x0600001E RID: 30 RVA: 0x000045E3 File Offset: 0x000027E3
		public void AddDefaultValue(string defName, string keylet, object defaultValue)
		{
			DefChangeTracker.defaultDefValues[defName + "_" + keylet] = defaultValue;
		}

		// Token: 0x0600001F RID: 31 RVA: 0x000045FC File Offset: 0x000027FC
		public T GetDefaultValue<T>(string defName, string keylet) where T : class
		{
			return this.GetDefaultValue<T>(defName, keylet, default(T));
		}

		// Token: 0x06000020 RID: 32 RVA: 0x0000461A File Offset: 0x0000281A
		public T GetDefaultValue<T>(string defName, string keylet, T defaultValue)
		{
			if (DefChangeTracker.defaultDefValues.ContainsKey(defName + "_" + keylet))
			{
				return (T)((object)DefChangeTracker.defaultDefValues[defName + "_" + keylet]);
			}
			return defaultValue;
		}

		// Token: 0x06000021 RID: 33 RVA: 0x00004651 File Offset: 0x00002851
		public bool HasDefaultValueFor(string defName, string keylet)
		{
			return DefChangeTracker.defaultDefValues.ContainsKey(defName + "_" + keylet);
		}

		// Token: 0x06000022 RID: 34 RVA: 0x0000466C File Offset: 0x0000286C
		public bool IsChanged(string defName)
		{
			foreach (string text in DefChangeTracker.defaultDefValues.Keys)
			{
				string[] array = text.Split('_', StringSplitOptions.None);
				if (string.Join("_", array.Take<string>(array.Length - 1).ToArray<string>()) == defName)
				{
					return true;
				}
			}
			return false;
		}

		// Token: 0x06000023 RID: 35 RVA: 0x000046F0 File Offset: 0x000028F0
		public void UpdateToNewValue<T>(string defName, string keylet, T value, ref T refToChange) where T : IComparable
		{
			if (value.CompareTo(refToChange) == 0)
			{
				return;
			}
			T defaultValue = this.GetDefaultValue<T>(defName, keylet, refToChange);
			refToChange = value;
			if (defaultValue.CompareTo(value) == 0)
			{
				DefChangeTracker.defaultDefValues.Remove(defName + "_" + keylet);
				return;
			}
			if (!DefChangeTracker.defaultDefValues.ContainsKey(defName + "_" + keylet))
			{
				DefChangeTracker.defaultDefValues[defName + "_" + keylet] = defaultValue;
			}
		}

		// Token: 0x06000024 RID: 36 RVA: 0x00004794 File Offset: 0x00002994
		public bool GetFirstDefaultValue(out string defName, out string keylet, out object o)
		{
			if (DefChangeTracker.defaultDefValues == null || DefChangeTracker.defaultDefValues.Count == 0)
			{
				defName = null;
				keylet = null;
				o = null;
				return false;
			}
			KeyValuePair<string, object> keyValuePair = DefChangeTracker.defaultDefValues.First<KeyValuePair<string, object>>();
			string[] array = keyValuePair.Key.Split('_', StringSplitOptions.None);
			defName = string.Join("_", array.Take<string>(array.Length - 1).ToArray<string>());
			keylet = array[array.Length - 1];
			o = keyValuePair.Value;
			return true;
		}

		// Token: 0x06000025 RID: 37 RVA: 0x0000480C File Offset: 0x00002A0C
		public bool GetFirstDefaultValueFor(string defName, out string keylet, out object o)
		{
			if (DefChangeTracker.defaultDefValues != null && DefChangeTracker.defaultDefValues.Count > 0)
			{
				foreach (KeyValuePair<string, object> keyValuePair in DefChangeTracker.defaultDefValues)
				{
					string[] array = keyValuePair.Key.Split('_', StringSplitOptions.None);
					if (string.Join("_", array.Take<string>(array.Length - 1).ToArray<string>()) == defName)
					{
						keylet = array[array.Length - 1];
						o = keyValuePair.Value;
						return true;
					}
				}
			}
			keylet = null;
			o = null;
			return false;
		}

		// Token: 0x06000026 RID: 38 RVA: 0x000048C0 File Offset: 0x00002AC0
		public IEnumerable<T> GetAllWithKeylet<T>(string keylet)
		{
			DefChangeTracker.<GetAllWithKeylet>d__11<T> <GetAllWithKeylet>d__ = new DefChangeTracker.<GetAllWithKeylet>d__11<T>(-2);
			<GetAllWithKeylet>d__.<>3__keylet = keylet;
			return <GetAllWithKeylet>d__;
		}

		// Token: 0x06000027 RID: 39 RVA: 0x000048D0 File Offset: 0x00002AD0
		public bool Remove(string defName, string keylet)
		{
			return DefChangeTracker.defaultDefValues.Remove(defName + "_" + keylet);
		}

		// Token: 0x06000028 RID: 40 RVA: 0x000048E8 File Offset: 0x00002AE8
		public void ExposeSetting<T>(string defName, string keylet, ref T value) where T : IComparable
		{
			if (Scribe.mode == 2)
			{
				T defaultValue = Settings.defTracker.GetDefaultValue<T>(defName, keylet, value);
				Scribe_Values.Look<T>(ref value, "DSU_" + defName + "_" + keylet, defaultValue, false);
				if (defaultValue.CompareTo(value) != 0)
				{
					DefChangeTracker.defaultDefValues[defName + "_" + keylet] = defaultValue;
				}
				else
				{
					DefChangeTracker.defaultDefValues.Remove(defName + "_" + keylet);
				}
			}
			if (Scribe.mode == 1 && !this.IsDefaultValue<T>(defName, keylet, value))
			{
				Scribe_Values.Look<T>(ref value, "DSU_" + defName + "_" + keylet, value, true);
			}
		}

		// Token: 0x06000029 RID: 41 RVA: 0x000049B0 File Offset: 0x00002BB0
		public void ExposeSettingDeep<T>(string defName, string keylet, ref T value) where T : class
		{
			if (DefChangeTracker.defaultDefValues.ContainsKey(defName + "_" + keylet))
			{
				Scribe_Deep.Look<T>(ref value, "DSU_" + defName + "_" + keylet, null);
				if (value == null)
				{
					value = (T)((object)DefChangeTracker.defaultDefValues[defName + "_" + keylet]);
					DefChangeTracker.defaultDefValues.Remove(defName + "_" + keylet);
					return;
				}
			}
			else
			{
				T t = default(T);
				Scribe_Deep.Look<T>(ref t, "DSU_" + defName + "_" + keylet, null);
				if (t != null)
				{
					DefChangeTracker.defaultDefValues[defName + "_filter"] = value;
					value = t;
				}
			}
		}

		// Token: 0x0600002A RID: 42 RVA: 0x00004A88 File Offset: 0x00002C88
		public bool IsDefaultValue<T>(string defName, string keylet, T value) where T : IComparable
		{
			string text = defName + "_" + keylet;
			if (!DefChangeTracker.defaultDefValues.ContainsKey(text))
			{
				return true;
			}
			T t = (T)((object)DefChangeTracker.defaultDefValues[text]);
			return value.CompareTo(t) == 0;
		}

		// Token: 0x04000026 RID: 38
		private static Dictionary<string, object> defaultDefValues = new Dictionary<string, object>();
	}
}
