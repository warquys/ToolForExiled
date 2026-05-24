using System;
using System.Linq;
using CommandSystem;
using Exiled.API.Enums;
using Exiled.API.Features;
using Exiled.Permissions.Extensions;
using RemoteAdmin.Communication;
using UnityEngine;

namespace ToolForExiled.Commands
{
	[CommandHandler(typeof(RemoteAdminCommandHandler))]
	public class GetMapPoint : ICommand
	{
		public string Command
		{
			get
			{
				return ToolForExiledPlugin.Instance.Translation.GetMapPointCommand;
			}
		}

		public string[] Aliases
		{
			get
			{
				return ToolForExiledPlugin.Instance.Translation.GetMapPointAliases;
			}
		}

		public string Description
		{
			get
			{
				return ToolForExiledPlugin.Instance.Translation.GetMapPointDescription;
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
			Player player = Player.Get(sender);
			if (player == null)
			{
				response = ToolForExiledPlugin.Instance.Translation.YourNotPlayer;
				return false;
			}
			if (!Permissions.CheckPermission(player, "ConfigHelp"))
			{
				response = ToolForExiledPlugin.Instance.Translation.NoPermission;
				return false;
			}
			bool refSurface = arguments.Contains("surface");
			RoomPoint point;
			if (arguments.Contains("me"))
			{
				if (refSurface)
				{
					point = new RoomPoint(Room.Get(RoomType.Surface), player.Position, player.Rotation);
				}
				else
				{
					point = new RoomPoint(player.Position, player.Rotation);
				}
			}
			else
			{
				Transform cameraTransform = player.CameraTransform;
				RaycastHit recastHit;
				Physics.Raycast(cameraTransform.position, cameraTransform.forward, out recastHit, 100f);
				Vector3 hit = recastHit.point + Vector3.up * 0.1f;
				if (refSurface)
				{
					point = new RoomPoint(Room.Get(RoomType.Surface), hit, Quaternion.identity);
				}
				else
				{
					point = new RoomPoint(hit, Quaternion.identity);
				}
			}
			response = string.Concat(new string[]
			{
				"\nThe position ",
				(arguments.Count != 0) ? "where you stand" : "you are looking at",
				" as RoomPoint (change , to . in the syml config):",
				string.Format("\n  room: {0}", point.RoomType),
				string.Format("\n  x: {0}", point.position.x),
				string.Format("\n  y: {0}", point.position.y),
				string.Format("\n  z: {0}", point.position.z)
			});
			Log.Info(string.Format("{0}, {1}, {2}, {3}", new object[]
			{
				point.RoomType,
				point.position.x,
				point.position.y,
				point.position.z
			}));
			CommandSender commandSender = sender as CommandSender;
			if (commandSender != null)
			{
				RaClipboard.Send(commandSender, RaClipboard.RaClipBoardType.PlayerId, string.Format("{0} {1} {2} {3}", new object[]
				{
					point.RoomType,
					point.position.x,
					point.position.y,
					point.position.z
				}));
			}
			return true;
		}
	}
}
