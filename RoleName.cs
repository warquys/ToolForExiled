using System;
using System.ComponentModel;

namespace ToolForExiled
{
	public class RoleName
	{
		public RoleInformation Role { get; set; }

		public string NameNoSpace { get; set; }

		[Description("Used for Cassie spelling.")]
		public string NameSpaced { get; set; }

		public RoleName()
		{
			this.Role = new RoleInformation();
			this.NameSpaced = "";
			this.NameSpaced = "";
		}

		public RoleName(RoleInformation role, string nameNoSpace, string nameSpaced)
		{
			this.Role = role;
			this.NameNoSpace = nameNoSpace;
			this.NameSpaced = nameSpaced;
		}

		public void Deconstruct(out string nameSpaced, out string nameNoSpace)
		{
			nameNoSpace = this.NameNoSpace;
			nameSpaced = this.NameSpaced;
		}
	}
}
