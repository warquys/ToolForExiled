using System;
using System.ComponentModel;
using Exiled.API.Interfaces;

namespace ToolForExiled
{
	public class ToolForExiledConfig : IConfig
	{
		public bool IsEnabled { get; set; } = true;

        public bool Debug { get; set; }

		public string AnnoncerName { get; set; } = "Cassie";

		[Description("Use to avoid the rate limite of hint and broadcast")]
		public float MinTimeBetweenHint { get; set; } = 1f;
	}
}
