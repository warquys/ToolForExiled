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
    private static readonly Dictionary<Event<SendDataPlayerEventArgs>, (ICollection Sync, ICollection Async)> _handlerLists = new();
    private static readonly Dictionary<RoleTypeId, Event<SendDataPlayerEventArgs>> _sendPlayerDataByRole = new();

    // Backing field of the LabAPI event PlayerEvents.ValidatedVisibility (read only, never written).
    private static readonly FieldInfo ValidatedVisibilityField = typeof(LabApi.Events.Handlers.PlayerEvents).GetField(nameof(LabApi.Events.Handlers.PlayerEvents.ValidatedVisibility), BindingFlags.Static | BindingFlags.NonPublic | BindingFlags.Public);

    /// <summary>
    /// True when a plugin listens to the LabAPI event <c>PlayerEvents.ValidatedVisibility</c> (or when its field cannot be read).
    /// </summary>
    internal static bool HasValidatedVisibilityHandler => ValidatedVisibilityField == null || ValidatedVisibilityField.GetValue(null) != null;

    /// <summary>
    /// Same as <see cref="SendPlayerData"/>, but only called when the player to see has this role:
    /// prefer it, the legacy event is called for every pair of players at each tick.
    /// </summary>
    public static Event<SendDataPlayerEventArgs> GetSendPlayerData(RoleTypeId targetRole)
    {
        if (!_sendPlayerDataByRole.TryGetValue(targetRole, out var ev))
            _sendPlayerDataByRole[targetRole] = ev = new Event<SendDataPlayerEventArgs>();
        return ev;
    }

    internal static Event<SendDataPlayerEventArgs> FindSendPlayerData(RoleTypeId targetRole)
        => _sendPlayerDataByRole.TryGetValue(targetRole, out var ev) ? ev : null;

    /// <summary>
    /// Whether an event has listeners, and async ones (they may keep the arguments: no reuse then).
    /// The handler lists are read once per event instance, then only their Count.
    /// </summary>
    internal static void CountHandlers(Event<SendDataPlayerEventArgs> ev, ref bool any, ref bool async)
    {
        if (ev == null) return;
        if (!_handlerLists.TryGetValue(ev, out var lists))
            _handlerLists[ev] = lists = (InnerEventField?.GetValue(ev) as ICollection, InnerAsyncEventField?.GetValue(ev) as ICollection);

        // Unknown Exiled layout: assume someone listens.
        if (lists.Sync == null || lists.Async == null)
        {
            any = async = true;
            return;
        }

        if (lists.Sync.Count != 0) any = true;
        if (lists.Async.Count != 0) any = async = true;
    }

    /// <summary>
    /// True when a plugin listens to <see cref="SendPlayerData"/> or to one of <see cref="GetSendPlayerData(RoleTypeId)"/>.
    /// </summary>
    internal static bool HasSendPlayerDataHandler
    {
        get
        {
            bool any = false, async = false;
            CountHandlers(_sendPlayerEventArgs, ref any, ref async);
            foreach (var ev in _sendPlayerDataByRole.Values)
            {
                if (any) break;
                CountHandlers(ev, ref any, ref async);
            }
            return any;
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
