using System;
using System.Xml;
using Verse;

namespace LWM.DeepStorage
{
	// Token: 0x02000009 RID: 9
	public class PatchMessage : PatchOperation
	{
		// Token: 0x0600002F RID: 47 RVA: 0x00004C08 File Offset: 0x00002E08
		protected override bool ApplyWorker(XmlDocument xml)
		{
			Log.Message(this.message);
			return true;
		}

		// Token: 0x04000028 RID: 40
		protected string message;
	}
}
