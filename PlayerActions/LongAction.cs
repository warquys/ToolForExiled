using System;
using System.Collections.Generic;
using Exiled.API.Features;
using MEC;

namespace ToolForExiled.PlayerActions
{
	public class LongAction
	{
		private float MinTimeBetweenFrame
		{
			get
			{
				return ToolForExiledPlugin.Instance.Config.MinTimeBetweenHint;
			}
		}

		public float Progress { get; private set; }

		public int TotalSlice { get; }

		public float TimeForEachSlice { get; }

		public Player Player { get; }

		public Func<Player, bool> CheckAction { get; set; }

		public Action<Player> EndAction { get; set; }

		public IProgressActionDisplayer ProgressActionShower { get; set; }

		public LongAction(int totalSlice, float timeForAllAction, Player player)
		{
			this.Progress = 0f;
			this.TotalSlice = Math.Max(totalSlice, 1);
			this.TimeForEachSlice = timeForAllAction / (float)totalSlice;
			this.Player = player;
			this.LastDisplay = Timing.LocalTime - this.MinTimeBetweenFrame * 2f;
		}

		public void StartAction()
		{
			Timing.RunCoroutine(MECExtensionMethods2.RerouteExceptions(this.ActionCoroutine(), delegate(Exception ex)
			{
				Log.Error(string.Format("Failed long action of {0}, {1}.", ex, this.Player));
			}), "kill_at_rest_(waitinforplayer)");
		}

		private IEnumerator<float> ActionCoroutine()
		{
			int num;
			for (int i = 0; i < this.TotalSlice; i = num + 1)
			{
				this.Progress = (float)i / (float)this.TotalSlice * 100f;
				if (this.LastDisplay + this.MinTimeBetweenFrame < Timing.LocalTime)
				{
					try
					{
						this.LastDisplay = Timing.LocalTime;
						float time = Math.Max(this.MinTimeBetweenFrame, this.TimeForEachSlice) + 0.5f;
						IProgressActionDisplayer progressActionShower = this.ProgressActionShower;
						if (progressActionShower != null)
						{
							progressActionShower.ShowLoading(this.Player, this.Progress, time);
						}
					}
					catch (Exception ex)
					{
						Log.Error(ex);
						throw;
					}
				}
				yield return Timing.WaitForSeconds(this.TimeForEachSlice);
				if (this.CheckAction != null && !this.CheckAction(this.Player))
				{
					IProgressActionDisplayer progressActionShower2 = this.ProgressActionShower;
					if (progressActionShower2 != null)
					{
						progressActionShower2.ClearLoading(this.Player);
					}
					yield break;
				}
				num = i;
			}
			IProgressActionDisplayer progressActionShower3 = this.ProgressActionShower;
			if (progressActionShower3 != null)
			{
				progressActionShower3.ShowLoading(this.Player, 100f, this.TimeForEachSlice);
			}
			if (this.EndAction != null)
			{
				this.EndAction(this.Player);
			}
			yield break;
		}

		private const float NetworkOffset = 0.5f;

		private float LastDisplay;
	}
}
