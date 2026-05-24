using System;
using System.Collections;
using System.Collections.Generic;
using MEC;

namespace ToolForExiled
{
	public class CoolDown : IEnumerator<float>, IDisposable, IEnumerator
	{
		public float Duration { get; }

		public bool IsActive
		{
			get
			{
				return this.CurrentCooldown > 0f;
			}
		}

		public float CurrentCooldown
		{
			get
			{
				return this._coolDownTime - Timing.LocalTime;
			}
		}

		float IEnumerator<float>.Current
		{
			get
			{
				return this._coolDownTime;
			}
		}

		object IEnumerator.Current
		{
			get
			{
				return this._coolDownTime;
			}
		}

		public CoolDown(float duration)
		{
			this.Duration = duration;
		}

		public bool NotAllow(out string message)
		{
			if (!this.IsActive)
			{
				message = string.Empty;
				return false;
			}
			message = ToolForExiledPlugin.Instance.Translation.CoolDown;
			ToolForExiledPlugin.Instance.IgnoreCaseReplaces<string>(ref message, "%time%", this.CurrentCooldown.ToString());
			return true;
		}

		public float WaitEnd()
		{
			return this._coolDownTime;
		}

		public void Start()
		{
			this._coolDownTime = Timing.WaitForSeconds(this._coolDownTime);
		}

		public void Reset()
		{
			this._coolDownTime = 0f;
		}

		void IDisposable.Dispose()
		{
		}

		bool IEnumerator.MoveNext()
		{
			return this.IsActive;
		}

		internal float _coolDownTime;
	}
}
