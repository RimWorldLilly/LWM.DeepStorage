using System;
using RimWorld;
using UnityEngine;
using Verse;

namespace LWM.DeepStorage
{
	// Token: 0x02000023 RID: 35
	public class Dialog_CompSettings : Dialog_RenameBuildingStorage_CreateNew
	{
		// Token: 0x06000093 RID: 147 RVA: 0x00008740 File Offset: 0x00006940
		public Dialog_CompSettings(ThingWithComps parent)
			: base(parent as IStorageGroupMember)
		{
			this.cds = DSStorageGroupUtility.GetOrTryMakeCompFrom(parent);
			this.parent = parent;
			if (this.cds == null)
			{
				return;
			}
			if (!(parent is IStorageGroupMember))
			{
				Log.Warning("LWM.DeepStorage: Dialog_CompSettings called but " + ((parent != null) ? parent.ToString() : null) + " is not an IStorageGroupMember");
				return;
			}
		}

		// Token: 0x1700000D RID: 13
		// (get) Token: 0x06000094 RID: 148 RVA: 0x000087AA File Offset: 0x000069AA
		public override Vector2 InitialSize
		{
			get
			{
				return new Vector2(500f, 500f);
			}
		}

		// Token: 0x06000095 RID: 149 RVA: 0x000087BB File Offset: 0x000069BB
		public override void PreOpen()
		{
			base.PreOpen();
			if (this.cds == null)
			{
				return;
			}
			this.curMaxNumStacks = this.cds.MaxNumberStacks;
			this.origName = this.curName;
			this.origMaxNumStacks = this.curMaxNumStacks;
		}

		// Token: 0x06000096 RID: 150 RVA: 0x000087F8 File Offset: 0x000069F8
		public override void DoWindowContents(Rect inRect)
		{
			if (this.cds == null)
			{
				Log.Error("CompDeepStorage is null - this should never happen");
				return;
			}
			bool flag = false;
			if (Event.current.type == 4 && Event.current.keyCode == 13)
			{
				flag = true;
				Event.current.Use();
			}
			Rect rect = GenUI.ContractedBy(inRect, 10f);
			GUI.BeginGroup(rect);
			GUI.color = Color.white;
			Text.Font = 2;
			float num = 0f;
			Widgets.Label(0f, ref num, rect.width, Translator.Translate("LWMDS_BuildingSettings"), default(TipSignal));
			Text.Font = 1;
			Widgets.DrawLineHorizontal(0f, num + 6f, rect.width - 10f);
			num += 15f;
			Text.Font = 2;
			Widgets.Label(0f, ref num, rect.width, TranslatorFormattedStringExtensions.Translate("LWMDS_PerBuildingSettings", DSStorageGroupUtility.GetDefaultLabelFor(this.parent)), Translator.Translate("LWMDS_PerBuildingSettingsDesc"));
			Text.Font = 1;
			IStorageGroupMember storageGroupMember = this.parent as IStorageGroupMember;
			StorageGroup storageGroup = ((storageGroupMember != null) ? storageGroupMember.Group : null);
			Rect rect2;
			if (storageGroup != null && storageGroup.MemberCount > 1)
			{
				rect2..ctor(0f, num, rect.width, 25f);
				Widgets.Label(rect2, TranslatorFormattedStringExtensions.Translate("LWMDS_ApplyChangesToGroup", storageGroup.MemberCount));
				if (Mouse.IsOver(rect2))
				{
					TooltipHandler.TipRegion(rect2, TranslatorFormattedStringExtensions.Translate("LWMDS_ApplyChangesToGroupDesc", storageGroup.MemberCount));
				}
				num += 30f;
			}
			Widgets.DrawLineHorizontal(0f, num + 6f, rect.width - 10f);
			num += 15f;
			string text = Widgets.TextEntryLabeled(new Rect(0f, num, rect.width - 100f, 23f), Translator.Translate("Rename"), this.curName);
			if (text.Length < this.MaxNameLength)
			{
				this.curName = text;
			}
			if (storageGroup != null)
			{
				rect2..ctor(rect.width - 95f, num, 45f, 23f);
				if (Mouse.IsOver(rect2))
				{
					TooltipHandler.TipRegion(rect2, Translator.Translate("LWMDS_DefaultRemoveNameDesc"));
				}
				if (Widgets.ButtonText(rect2, (storageGroup.MemberCount > 1) ? Translator.Translate("Default") : Translator.Translate("LWMDS_Remove"), true, false, true, null))
				{
					IStorageGroupMember storageGroupMember2 = this.parent as IStorageGroupMember;
					if (storageGroupMember2 != null)
					{
						StorageGroup group = storageGroupMember2.Group;
						string text2 = ((group != null) ? group.RenamableLabel : null);
						if (text2 != null)
						{
							storageGroupMember2.Group.RenamableLabel = null;
							this.curName = StorageGroupManager.NewStorageName(storageGroupMember2.Group.BaseLabel);
							storageGroupMember2.Group.RenamableLabel = text2;
						}
					}
				}
			}
			if (this.origName != this.curName && (!GenText.NullOrEmpty(this.origName) || !GenText.NullOrEmpty(this.curName)))
			{
				rect2..ctor(rect.width - 45f, num, 45f, 23f);
				if (Widgets.ButtonText(rect2, Translator.Translate("ResetButton"), true, false, true, null))
				{
					this.curName = this.origName;
				}
			}
			num += 28f;
			Widgets.Label(0f, ref num, rect.width, TranslatorFormattedStringExtensions.Translate("LWMDS_CurrentMaxNumStacksTotals", this.curMaxNumStacks, this.curMaxNumStacks * GenCollection.EnumerableCount(GenAdj.OccupiedRect(this.parent).Cells)), default(TipSignal));
			Widgets.Label(0f, ref num, rect.width, TranslatorFormattedStringExtensions.Translate("LWMDS_DefaultMaxNumStacksTotals", this.cds.CdsProps.maxNumberStacks, this.cds.CdsProps.maxNumberStacks * GenCollection.EnumerableCount(GenAdj.OccupiedRect(this.parent).Cells)), default(TipSignal));
			string text3 = this.curMaxNumStacks.ToString();
			Widgets.TextFieldNumericLabeled<int>(new Rect(0f, num, rect.width - 100f, 46f), Translator.Translate("LWM_DS_maxNumStacks"), ref this.curMaxNumStacks, ref text3, 0f, 1024f);
			if (this.curMaxNumStacks != this.cds.CdsProps.maxNumberStacks && Widgets.ButtonText(new Rect(rect.width - 95f, num, 45f, 23f), Translator.Translate("Default"), true, false, true, null))
			{
				this.curMaxNumStacks = this.cds.CdsProps.maxNumberStacks;
			}
			if (this.curMaxNumStacks != this.origMaxNumStacks && Widgets.ButtonText(new Rect(rect.width - 45f, num, 45f, 23f), Translator.Translate("ResetButton"), true, false, true, null))
			{
				this.curMaxNumStacks = this.origMaxNumStacks;
			}
			num += 50f;
			if (Widgets.ButtonText(new Rect(15f, inRect.height - 35f - 15f, inRect.width - 15f - 15f, 35f), "OK", true, true, true, null) || flag)
			{
				AcceptanceReport acceptanceReport = this.NameIsValid(this.curName);
				if (!GenText.NullOrEmpty(this.curName) && !acceptanceReport.Accepted && !(this.curName == this.origName))
				{
					if (GenText.NullOrEmpty(acceptanceReport.Reason))
					{
						Messages.Message(Translator.Translate("NameIsInvalid"), MessageTypeDefOf.RejectInput, false);
						return;
					}
					Messages.Message(acceptanceReport.Reason, MessageTypeDefOf.RejectInput, false);
				}
				else
				{
					Log.Warning("Setting max num stacks to " + this.curMaxNumStacks.ToString());
					this.cds.MaxNumberStacks = this.curMaxNumStacks;
					this.OnRenamed(this.curName);
					Find.WindowStack.TryRemove(this, true);
				}
			}
			else if (Widgets.ButtonText(new Rect(15f, inRect.height - 35f - 15f - 50f, inRect.width - 15f - 15f, 35f), Translator.Translate("Default"), true, false, true, null))
			{
				this.RemoveName();
				this.cds.ResetSettings();
				Find.WindowStack.TryRemove(this, true);
			}
			GUI.EndGroup();
		}

		// Token: 0x06000097 RID: 151 RVA: 0x00008EEC File Offset: 0x000070EC
		protected override void OnRenamed(string name)
		{
			if (this.origName == this.curName)
			{
				return;
			}
			if (GenText.NullOrEmpty(this.origName) && GenText.NullOrEmpty(this.curName))
			{
				return;
			}
			if (GenText.NullOrEmpty(this.curName))
			{
				this.RemoveName();
				return;
			}
			if ((this.parent as IStorageGroupMember).Group == null)
			{
				base.OnRenamed(name);
				return;
			}
			(this.parent as IStorageGroupMember).Group.RenamableLabel = name;
		}

		// Token: 0x06000098 RID: 152 RVA: 0x00008F6C File Offset: 0x0000716C
		private void RemoveName()
		{
			IStorageGroupMember storageGroupMember = this.parent as IStorageGroupMember;
			if (storageGroupMember.Group == null)
			{
				return;
			}
			if (storageGroupMember.Group.MemberCount == 1)
			{
				this.curName = "";
				this.origName = this.curName;
				StorageGroupUtility.SetStorageGroup(storageGroupMember, null, true);
				return;
			}
			storageGroupMember.Group.RenamableLabel = null;
			storageGroupMember.Group.RenamableLabel = StorageGroupManager.NewStorageName(storageGroupMember.Group.BaseLabel);
			this.curName = storageGroupMember.Group.RenamableLabel;
			this.origName = this.curName;
		}

		// Token: 0x0400006E RID: 110
		private CompDeepStorage cds;

		// Token: 0x0400006F RID: 111
		private ThingWithComps parent;

		// Token: 0x04000070 RID: 112
		private string origName = "";

		// Token: 0x04000071 RID: 113
		private int curMaxNumStacks;

		// Token: 0x04000072 RID: 114
		private int origMaxNumStacks;
	}
}
