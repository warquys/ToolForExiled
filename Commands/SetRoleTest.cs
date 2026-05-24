using System;
using CommandSystem;
using Exiled.API.Enums;
using Exiled.API.Features;
using PlayerRoles;

namespace ToolForExiled.Commands
{
	[CommandHandler(typeof(RemoteAdminCommandHandler))]
	public class SetRoleTest : ICommand
	{
		public string Command
		{
			get
			{
				return "SetRoleTest";
			}
		}

		public string[] Aliases
		{
			get
			{
				return new string[0];
			}
		}

		public string Description
		{
			get
			{
				return "testSR";
			}
		}

		public bool SanitizeResponse
		{
			get
			{
				return true;
			}
		}

		public bool Execute(ArraySegment<string> arguments, ICommandSender sender, out string response)
		{
			new RoleInformation(RoleTypeId.Scp096).SetRole(Player.Get(sender), new object[]
			{
				RoleSpawnFlags.None,
				SpawnReason.None
			});
			response = "Set class";
			return true;
		}
	}
}
