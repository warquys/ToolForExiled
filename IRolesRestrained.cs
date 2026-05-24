using System;
using System.Collections.Generic;

namespace ToolForExiled
{
	public interface IRolesRestrained
	{
		IEnumerable<RoleInformation> ValidRoles { get; }
	}
}
