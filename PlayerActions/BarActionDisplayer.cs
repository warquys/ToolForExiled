using System;
using System.ComponentModel;
using System.Text;
using Exiled.API.Features;
using UnityEngine;

namespace ToolForExiled.PlayerActions
{
	public class BarActionDisplayer : IProgressActionDisplayer
	{
		public int BarLength { get; set; } = 20;

		[Description("If false, hint will be use.")]
		public bool UseBroadcast { get; set; } = true;

		public string LoadingStarBarString { get; set; } = "<mspace=0.65em>[";

		public char LoadingHeadChar { get; set; } = '>';

		public char LoadingFullChar { get; set; } = '=';

		public char LoadingEmptyChar { get; set; } = ' ';

		public string LoadingEndBarString { get; set; } = "]</mspace>";

		public void ClearLoading(Player player)
		{
			if (this.UseBroadcast)
			{
				player.ClearBroadcasts();
				return;
			}
			player.ShowHint(string.Empty, 0.1f);
		}

		public void ShowLoading(Player player, float progress, float duration)
		{
			this.stringBuilder.Clear();
			progress = Mathf.Ceil(progress);
			if (progress == 100f)
			{
				this.stringBuilder.Clear();
				this.stringBuilder.Append(this.LoadingStarBarString);
				this.stringBuilder.Append(new string(this.LoadingFullChar, this.BarLength));
				this.stringBuilder.Append(this.LoadingEndBarString);
			}
			else
			{
				int fullChar = (int)Math.Ceiling((double)(progress / 100f * (float)this.BarLength));
				int emptyChar = this.BarLength - fullChar - 1;
				this.stringBuilder.Append(this.LoadingStarBarString);
				this.stringBuilder.Append(new string(this.LoadingFullChar, fullChar));
				if (emptyChar >= 0)
				{
					this.stringBuilder.Append(this.LoadingHeadChar);
				}
				this.stringBuilder.Append(new string(this.LoadingEmptyChar, Math.Max(emptyChar, 0)));
				this.stringBuilder.Append(this.LoadingEndBarString);
			}
			if (this.UseBroadcast)
			{
				player.Broadcast((ushort)Math.Min(Math.Ceiling((double)duration), 65535.0), this.stringBuilder.ToString(), global::Broadcast.BroadcastFlags.Normal, true);
				return;
			}
			player.ShowHint(this.stringBuilder.ToString(), (float)((ushort)Math.Min(Math.Ceiling((double)duration), 65535.0)));
		}

		private readonly StringBuilder stringBuilder = new StringBuilder();
	}
}
