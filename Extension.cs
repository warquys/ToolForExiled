using System;
using System.Collections;
using System.Collections.Generic;
using System.Reflection;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Exiled.API.Extensions;
using Exiled.Events.Features;
using Mirror;
using PlayerRoles;
using PlayerRoles.Visibility;
using ToolForExiled.Patch;

namespace ToolForExiled;

public static class Extension
{
    private static Dictionary<Player, ExtensionData> _extensionData = new();
    private static Event<SendDataPlayerEventArgs> _sendPlayerEventArgs = new Event<SendDataPlayerEventArgs>();

    /// <summary>
    /// Number of players whose <see cref="InvisibleMode"/> is not <see cref="InvisibleMode.None"/>.
    /// </summary>
    internal static int InvisibleCount { get; private set; }

    private static readonly FieldInfo InnerEventField = typeof(Event<SendDataPlayerEventArgs>).GetField("innerEvent", BindingFlags.Instance | BindingFlags.NonPublic);
    private static readonly FieldInfo InnerAsyncEventField = typeof(Event<SendDataPlayerEventArgs>).GetField("innerAsyncEvent", BindingFlags.Instance | BindingFlags.NonPublic);
    private static Event<SendDataPlayerEventArgs> _handlersOf;
    private static ICollection _handlers, _asyncHandlers;

    /// <summary>
    /// True when a plugin listens to <see cref="SendPlayerData"/>.
    /// Read for each pair of players: the lists are fetched once per event instance.
    /// </summary>
    internal static bool HasSendPlayerDataHandler
    {
        get
        {
            var ev = _sendPlayerEventArgs;
            if (ev == null) return false;
            if (!ReferenceEquals(ev, _handlersOf))
            {
                _handlersOf = ev;
                _handlers = InnerEventField?.GetValue(ev) as ICollection;
                _asyncHandlers = InnerAsyncEventField?.GetValue(ev) as ICollection;
            }

            // Unknown Exiled layout: assume someone listens.
            if (_handlers == null || _asyncHandlers == null) return true;
            return _handlers.Count != 0 || _asyncHandlers.Count != 0;
        }
    }

    /// <summary>
    /// Drop the data of a player who left (the dictionary kept every Player alive).
    /// </summary>
    internal static void Forget(Player player)
    {
        if (player == null || !_extensionData.TryGetValue(player, out var data)) return;
        if (data.invisibilityFlags != InvisibleMode.None) InvisibleCount--;
        _extensionData.Remove(player);
    }

    private static ExtensionData GetData(Player player)
    {
        if (player == null) throw new NullReferenceException();
        if (!_extensionData.TryGetValue(player, out var data))
        {
            _extensionData[player] = data = new ExtensionData();
        }

        return data;
    }

    extension (Player player)
    {
        public bool IsValid()
        {
            if (player == null) return false;
            if (player.ReferenceHub == null) return false;
            if (player.Role.Type == RoleTypeId.None) return false;
            if (!player.IsConnected) return false;
            return true;
        }

        public InvisibleMode InvisibleMode
        { 
            get => player != null && _extensionData.TryGetValue(player, out var data) ? data.invisibilityFlags : InvisibleMode.None; 
            set
            {
                var data = GetData(player);
                bool was = data.invisibilityFlags != InvisibleMode.None;
                bool now = value != InvisibleMode.None;
                if (was != now) InvisibleCount += now ? 1 : -1;
                data.invisibilityFlags = value;
            }
        }


        public void SendFakeEffectIntensity(EffectType effect, byte intensity = 1)
            => SendNetworkMessage(player, MirrorService.GetCustomVarMessage(player.ReferenceHub.playerEffectsController, writer =>
            {
                var effectId = player.GetEffect(effect);
                writer.WriteUInt(1); //Which SyncObject will be updated

                //SyncList Specific
                writer.WriteUInt(1); //The amount of changes
                writer.WriteByte((byte)SyncList<byte>.Operation.OP_SET);
                writer.WriteUInt((uint)effect); //effect id/index
                writer.WriteByte(intensity); // Intensity
            }, false));

        public void SendNetworkMessage<TNetworkMessage>(TNetworkMessage msg, int channel = 0)
                where TNetworkMessage : struct, NetworkMessage =>
                player.Connection?.Send(msg, channel);
    }

    extension (PlayerEvents)
    {
        public static Event<SendDataPlayerEventArgs> SendPlayerData
        { 
            get => _sendPlayerEventArgs; 
            set => _sendPlayerEventArgs = value; 
        } 
    }

    private class ExtensionData
    {
        public InvisibleMode invisibilityFlags;
    }
}
