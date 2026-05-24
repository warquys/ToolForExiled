using Exiled.API.Enums;
using Exiled.API.Extensions;
using Exiled.API.Features;
using Exiled.Events.EventArgs.Server;
using Exiled.Events.Features;
using Exiled.Events.Handlers;
using HarmonyLib;
using MEC;
using NorthwoodLib.Pools;
using PlayerRoles;
using SCPSLAudioApi.AudioCore;
using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Text;
using System.Text.RegularExpressions;
using UnityEngine;
using VoiceChat;

namespace ToolForExiled
{
	public class ToolForExiledPlugin : Plugin<ToolForExiledConfig, ToolForExiledTranslation>
	{

        public const int IdForAudio = 840;

        public const string CommandConfigPermission = "ConfigHelp";

        public const string RoundRest_CoroutineTag = "kill_at_rest_(waitinforplayer)";

        private Npc _soundAnnoncer;

        public Npc SoundAnnoncer
		{
			get
			{
				if (this._soundAnnoncer == null || this._soundAnnoncer.ReferenceHub == null)
				{
					this._soundAnnoncer = Npc.Spawn(base.Config.AnnoncerName, RoleTypeId.Spectator, false, null);
					Exiled.API.Features.Player.Dictionary.Remove(this._soundAnnoncer.GameObject);
					ReferenceHub.AllHubs.Remove(this._soundAnnoncer.ReferenceHub);
					this._soundAnnoncer.RemoteAdminPermissions = PlayerPermissions.AFKImmunity;
					AudioPlayerBase audioPlayerBase = AudioPlayerBase.Get(this.SoundAnnoncer.ReferenceHub);
					audioPlayerBase.Continue = true;
					audioPlayerBase.ShouldPlay = true;
					audioPlayerBase.BroadcastChannel = VoiceChatChannel.Intercom;
					this._soundAnnoncer.RankName = "Cassie";
					this._soundAnnoncer.RankColor = "light_green";
				}
				return this._soundAnnoncer;
			}
			set
			{
				this._soundAnnoncer = value;
			}
		}

		public static ToolForExiledPlugin Instance { get; private set; }

		public Harmony Harmony { get; private set; }

		public override string Author => "VT";

		public override string Name => "Tool For Exiled";

		public override string Prefix => "ToolForExiled".ToSnakeCase(true);

		public override Version Version => new Version("1.4.1");

		public override PluginPriority Priority => PluginPriority.Highest;

		public List<IRestable> Restables { get; set; } = new List<IRestable>();

		public override void OnEnabled()
		{
			ToolForExiledPlugin.Instance = this;
			Harmony = new Harmony(PluginInfo.PLUGIN_GUID);
			Harmony.DEBUG = Config.Debug;
			Harmony.PatchAll();
			Exiled.Events.Handlers.Server.RoundEnded -= OnRoundEnded;
			Exiled.Events.Handlers.Server.WaitingForPlayers.Subscribe(new CustomEventHandler(this.Rest));
			AudioPlayerBase.OnFinishedTrack += this.OnFinishTrack;
			base.OnEnabled();
		}

		public override void OnDisabled()
		{
			Exiled.Events.Handlers.Server.RoundEnded -= OnRoundEnded;
			Exiled.Events.Handlers.Server.WaitingForPlayers.Unsubscribe(new CustomEventHandler(this.Rest));
			AudioPlayerBase.OnFinishedTrack -= this.OnFinishTrack;
			Harmony.UnpatchAll(Harmony.Id);
			base.OnDisabled();
		}

		private void OnRoundEnded(RoundEndedEventArgs ev)
		{
			Rest();
		}

		public void OnFinishTrack(AudioPlayerBase playerBase, string track, bool directPlay, ref int nextQueuePos)
		{
			if (this._soundAnnoncer == null || this._soundAnnoncer.ReferenceHub == null)
			{
				return;
			}
			AudioPlayerBase myBase;
			if (!AudioPlayerBase.AudioPlayers.TryGetValue(this._soundAnnoncer.ReferenceHub, out myBase) || myBase != playerBase)
			{
				return;
			}
			this._soundAnnoncer.Destroy();
			this._soundAnnoncer = null;
		}

		public void Rest()
		{
			Log.Debug("Rest, base on Waiting For Players");
			Timing.CallDelayed(1f, delegate
			{
				try
				{
					if (this._soundAnnoncer != null)
					{
						this._soundAnnoncer.Destroy();
					}
				}
				catch
				{
				}
			});
			this._soundAnnoncer = null;
			Timing.KillCoroutines("kill_at_rest_(waitinforplayer)");
			this.Restables.ForEach(delegate (IRestable p)
			{
				p.Reset();
			});
		}

        public void IgnoreCaseReplaces<T>(ref string str, string pattern, T replacement)
        {
            str = Regex.Replace(str, pattern, replacement.ToString(), RegexOptions.IgnoreCase);
        }

        public void IgnoreCaseReplaces(ref string str, params (string pattern, string replacement)[] replacements)
        {
            if (string.IsNullOrWhiteSpace(str)) return;

            for (int i = 0; i < replacements.Length; i++)
            {
                IgnoreCaseReplaces(ref str, replacements[i].pattern, replacements[i].replacement);
            }
        }

        public void TryCassie(string message, string translation, string soundMessage)
        {
            try
            {
                if (!string.IsNullOrEmpty(message))
                {
                    if (!string.IsNullOrEmpty(translation))
                        Exiled.API.Features.Cassie.MessageTranslated(message, translation);
                    else
                        Exiled.API.Features.Cassie.Message(message);
                }
            }
            catch (Exception e)
            {
                Log.Error(e);
#if DEBUG
            throw;
#endif
            }
        }

        public void CassieConvertRoleName(RoleInformation role, out string withoutSpace, out string withSpace)
		{
			if (role.RoleSystem == RoleTypeSystem.Vanila || role.RoleSystem == RoleTypeSystem.Vanilla)
			{
                var roleTypeId = (RoleTypeId)role.RoleId;
                if (RoleExtensions.GetTeam(roleTypeId) == Team.SCPs)
                {
                    ConvertSCP(roleTypeId, out withoutSpace, out withSpace);
                    withoutSpace ??= string.Empty;
                    withSpace ??= string.Empty;
                    return;
                }
            }
            var roleName = Translation.RoleName.Find(p => p.Role == role);
            if (roleName != null)
            {
                roleName.Deconstruct(out withSpace, out withoutSpace);
                withoutSpace ??= string.Empty;
                withSpace ??= string.Empty;
                return;
            }

            withoutSpace = "";
            withSpace = "";
            return;
        }

		public void CassieConvertRoleName(Exiled.API.Features.Player player, out string withoutSpace, out string withSpace)
		{
            var hasCustomRole = player.HasCustomRole();
            var roleName = Translation.RoleName.Find(p => p.Role.IsValid(player, hasCustomRole));
            if (roleName != null)
            {
                roleName.Deconstruct(out withSpace, out withoutSpace);
                withoutSpace ??= string.Empty;
                withSpace ??= string.Empty;
                return;
            }

            if (!hasCustomRole && player.IsScp)
            {
                ConvertSCP(player.Role.Type, out withoutSpace, out withSpace);
                withoutSpace ??= string.Empty;
                withSpace ??= string.Empty;
                return;
            }

            withoutSpace = "";
            withSpace = "";
            return;
        }

        public static void ConvertSCP(RoleTypeId role, out string withoutSpace, out string withSpace)
        {
            if (!PlayerRoleLoader.TryGetRoleTemplate<PlayerRoleBase>(role, out var result))
            {
                withoutSpace = string.Empty;
                withSpace = string.Empty;
            }
            else
            {
                ConvertSCP(result.RoleName, out withoutSpace, out withSpace);
            }
        }

        public static void ConvertSCP(string roleName, out string withoutSpace, out string withSpace)
        {
            StringBuilder stringBuilder = StringBuilderPool.Shared.Rent();
            string[] array = roleName.Split('-', (char)StringSplitOptions.None);
            if (array.Length < 2)
            {
                Debug.LogError("Cassie role cannot be split by '-'. Possibly missing translation.");
                withoutSpace = "404";
                withSpace = "4 0 4";
                return;
            }

            withoutSpace = array[1];
            string text = withoutSpace;
            foreach (char value in text)
            {
                stringBuilder.Append(value);
                stringBuilder.Append(" ");
            }

            withSpace = StringBuilderPool.Shared.ToStringReturn(stringBuilder);
        }
    }
}
