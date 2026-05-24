using System;
using System.ComponentModel;
using Exiled.API.Features;

namespace ToolForExiled.PlayerActions
{
	public class PourcentageActionDisplayer : IProgressActionDisplayer
	{
		[Description("If false, hint will be use.")]
		public bool UseBroadcast { get; set; } = true;

		public string ProgressMessage { get; set; } = "%progress%";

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
			string message = this.ProgressMessage;
			ToolForExiledPlugin.Instance.IgnoreCaseReplaces<string>(ref message, "%progress%", progress.ToString());
			if (this.UseBroadcast)
			{
				player.Broadcast((ushort)Math.Min(Math.Ceiling((double)duration), 65535.0), message, global::Broadcast.BroadcastFlags.Normal, true);
				return;
			}
			player.ShowHint(message, (float)((ushort)Math.Min(Math.Ceiling((double)duration), 65535.0)));
		}

		public const string progress_Pattern = "%progress%";
	}
}
