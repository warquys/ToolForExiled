// CODE OF SYNAPSE, MIT

using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Exiled.Events.Features;
using LabApi.Events.Arguments.PlayerEvents;
using Mirror;
using PlayerRoles;
using PlayerRoles.FirstPersonControl;
using PlayerRoles.FirstPersonControl.NetworkMessages;
using PlayerRoles.Visibility;
using RelativePositioning;

namespace ToolForExiled.Patch;

[HarmonyPatch]
public static class SendPlayerDataPatch
{
    // When nobody is invisible and nobody listens to SendPlayerData, the game's own code runs:
    // the patch would only add work for each pair of players (40 players = 1 560 pairs per tick).
    private static bool Needed => Extension.InvisibleCount != 0 || Extension.HasSendPlayerDataHandler;

    // One ValidatedVisibility args instance per pair and per tick was the largest allocation source of a busy
    // server (40 players: 1 560 per tick). LabAPI subscribers read it synchronously, so a single instance is
    // reused; its get-only Player and Target are set through a dynamic method (null if LabAPI renames them).
    private static PlayerValidatedVisibilityEventArgs sharedVisibilityArgs;
    private static readonly Action<PlayerValidatedVisibilityEventArgs, LabApi.Features.Wrappers.Player, LabApi.Features.Wrappers.Player> setVisibilityPlayers = BuildVisibilitySetter();

    private static PlayerValidatedVisibilityEventArgs VisibilityArgs(ReferenceHub observer, ReferenceHub target, bool isVisible)
    {
        if (setVisibilityPlayers == null || sharedVisibilityArgs == null)
            return sharedVisibilityArgs = new PlayerValidatedVisibilityEventArgs(observer, target, isVisible);
        setVisibilityPlayers(sharedVisibilityArgs, LabApi.Features.Wrappers.Player.Get(observer), LabApi.Features.Wrappers.Player.Get(target));
        sharedVisibilityArgs.IsVisible = isVisible;
        return sharedVisibilityArgs;
    }

    private static Action<PlayerValidatedVisibilityEventArgs, LabApi.Features.Wrappers.Player, LabApi.Features.Wrappers.Player> BuildVisibilitySetter()
    {
        try
        {
            const System.Reflection.BindingFlags flags = System.Reflection.BindingFlags.Instance | System.Reflection.BindingFlags.NonPublic;
            var type = typeof(PlayerValidatedVisibilityEventArgs);
            var player = type.GetField("<Player>k__BackingField", flags);
            var target = type.GetField("<Target>k__BackingField", flags);
            if (player == null || target == null) return null;
            var method = new System.Reflection.Emit.DynamicMethod("SetVisibilityPlayers", typeof(void),
                [type, typeof(LabApi.Features.Wrappers.Player), typeof(LabApi.Features.Wrappers.Player)], typeof(SendPlayerDataPatch).Module, true);
            var il = method.GetILGenerator();
            il.Emit(System.Reflection.Emit.OpCodes.Ldarg_0);
            il.Emit(System.Reflection.Emit.OpCodes.Ldarg_1);
            il.Emit(System.Reflection.Emit.OpCodes.Stfld, player);
            il.Emit(System.Reflection.Emit.OpCodes.Ldarg_0);
            il.Emit(System.Reflection.Emit.OpCodes.Ldarg_2);
            il.Emit(System.Reflection.Emit.OpCodes.Stfld, target);
            il.Emit(System.Reflection.Emit.OpCodes.Ret);
            return (Action<PlayerValidatedVisibilityEventArgs, LabApi.Features.Wrappers.Player, LabApi.Features.Wrappers.Player>)
                method.CreateDelegate(typeof(Action<PlayerValidatedVisibilityEventArgs, LabApi.Features.Wrappers.Player, LabApi.Features.Wrappers.Player>));
        }
        catch (Exception e)
        {
            Log.Debug("ValidatedVisibility args are not reused: " + e.Message);
            return null;
        }
    }

    [HarmonyPrefix]
    [HarmonyPatch(typeof(FpcServerPositionDistributor), nameof(FpcServerPositionDistributor.GetNewSyncData))]
    public static bool GetNewData(ReferenceHub receiver, ReferenceHub target, FirstPersonMovementModule fpmm,
        bool isInvisible, out FpcSyncData __result)
    {
        __result = default;
        if (!Needed) return true;
        try
        {
            bool legacyAny = false, legacyAsync = false;
            Extension.CountHandlers(PlayerEvents.SendPlayerData, ref legacyAny, ref legacyAsync);
            __result = GetSyncData(Player.Get(receiver), Player.Get(target), fpmm, isInvisible, legacyAny, legacyAsync, out _);
            return false;
        }
        catch (Exception ex)
        {
            Log.Error("Player SendPlayerData Patch failed\n" + ex);
            __result = default;
            return true;
        }
    }

    [HarmonyPrefix]
    [HarmonyPatch(typeof(FpcServerPositionDistributor), nameof(FpcServerPositionDistributor.WriteAll))]
    public static bool WriteAll(ReferenceHub receiver, NetworkWriter writer)
    {
        if (!Needed) return true;

        // Nothing must be written before the end: on failure the game's code takes over.
        try
        {
            ushort num = 0;
            VisibilityController visibilityController = (receiver.roleManager.CurrentRole as ICustomVisibilityRole)?.VisibilityController;
            var playerReceiver = Player.Get(receiver);
            bool legacyAny = false, legacyAsync = false;
            Extension.CountHandlers(PlayerEvents.SendPlayerData, ref legacyAny, ref legacyAsync);
            foreach (var hub in ReferenceHub.AllHubs)
            {
                if (hub.isLocalPlayer || hub.netId == receiver.netId) continue;
                if (hub.roleManager.CurrentRole is not IFpcRole fpcRole) continue;

                var isInvisible = visibilityController != null && !visibilityController.ValidateVisibility(hub);
                PlayerValidatedVisibilityEventArgs playerValidatedVisibilityEventArgs = VisibilityArgs(receiver, hub, !isInvisible);
                LabApi.Events.Handlers.PlayerEvents.OnValidatedVisibility(playerValidatedVisibilityEventArgs);
                isInvisible = !playerValidatedVisibilityEventArgs.IsVisible;

                var newSyncData = GetSyncData(playerReceiver, Player.Get(hub), fpcRole.FpcModule, isInvisible, legacyAny, legacyAsync, out var canSee);
                if (canSee)
                {
                    FpcServerPositionDistributor._bufferPlayerIDs[num] = hub.PlayerId;
                    FpcServerPositionDistributor._bufferSyncData[num] = newSyncData;
                    num++;
                }

                // Same as the game: the role sync event may write fake role data (Exiled ChangeAppearance),
                // it needs a real writer (null made Exiled throw and the whole message was lost).
                RoleTypeId role = FpcServerPositionDistributor.GetVisibleRole(receiver, hub);
                NetworkWriterPooled roleWriter = NetworkWriterPool.Get();
                try
                {
                    RoleTypeId? overiedRole = FpcServerPositionDistributor._roleSyncEvent?.Invoke(hub, receiver, role, roleWriter);
                    if (overiedRole.HasValue)
                        role = overiedRole.Value;

                    if (!hub.roleManager.PreviouslySentRole.TryGetValue(receiver.netId, out var value) || value != role)
                        FpcServerPositionDistributor.SendRole(receiver, hub, role, roleWriter);
                }
                finally
                {
                    NetworkWriterPool.Return(roleWriter);
                }
            }

            writer.WriteUShort(num);
            for (int i = 0; i < num; i++)
            {
                writer.WriteRecyclablePlayerId(new RecyclablePlayerId(FpcServerPositionDistributor._bufferPlayerIDs[i]));
                FpcServerPositionDistributor._bufferSyncData[i].Write(writer);
            }
            return false;
        }
        catch (Exception ex)
        {
            Log.Error("Send Player Data Patch failed\n" + ex);
            return true;
        }
    }

    private static bool IsHiddenFrom(InvisibleMode mode, Player receiver) => mode switch
    {
        InvisibleMode.Full => true,
        InvisibleMode.Alive or InvisibleMode.Ghost => receiver.IsAlive,
        // InvisibleMode.Admin => !receiver.HasPermission("synapse.see.invisible"),
        InvisibleMode.Visual => receiver.Role.Type is not RoleTypeId.Scp079 and not RoleTypeId.Scp939
            and not RoleTypeId.Scp096 and not RoleTypeId.Spectator,
        _ => false,
    };

    // One instance for every pair when no handler is async (sync handlers do not keep it): no allocation per pair.
    private static readonly SendDataPlayerEventArgs SharedArgs = new(null, null);

    private static FpcSyncData GetSyncData(Player receiver, Player target,
        FirstPersonMovementModule firstPersonModule, bool isInvisible, bool legacyAny, bool legacyAsync, out bool canSee)
    {
        if (receiver == null || target == null)
        {
            canSee = false;
            return default;
        }

        if (Extension.InvisibleCount != 0 && IsHiddenFrom(target.InvisibleMode, receiver))
            isInvisible = true;

        PlayerMovementState movementState = firstPersonModule.SyncMovementState;
        bool isGrounded = firstPersonModule.IsGrounded;
        // The game keeps the relative position of each player: computing it again (waypoint search) for each pair was costly.
        RelativePosition position = firstPersonModule.RelativePosition;

        // The events only when a plugin listens: the legacy one for every target, the per-role one for its role.
        bool roleAny = false, roleAsync = false;
        var roleEvent = Extension.FindSendPlayerData(target.ReferenceHub.roleManager.CurrentRole.RoleTypeId);
        Extension.CountHandlers(roleEvent, ref roleAny, ref roleAsync);
        if (legacyAny || roleAny)
        {
            Vector3 worldPosition = firstPersonModule.Position;
            var ev = legacyAsync || roleAsync ? new SendDataPlayerEventArgs(receiver, target) : SharedArgs;
            ev.Reset(receiver, target);
            ev.Position = worldPosition;
            ev.IsGrounded = isGrounded;
            ev.IsInvisible = isInvisible;
            ev.MovementState = movementState;
            if (legacyAny && !Extension.InvokeDirect(PlayerEvents.SendPlayerData, ev))
                PlayerEvents.SendPlayerData.InvokeSafely(ev);
            if (roleAny && !Extension.InvokeDirect(roleEvent, ev))
                roleEvent.InvokeSafely(ev);
            isInvisible = ev.IsInvisible;
            movementState = ev.MovementState;
            isGrounded = ev.IsGrounded;
            if (ev.Position != worldPosition)
                position = new RelativePosition(ev.Position);
        }

        var prevSyncData = FpcServerPositionDistributor.GetPrevSyncData(receiver.ReferenceHub, target.ReferenceHub);
        var syncData = isInvisible
            ? default
            : new FpcSyncData(prevSyncData, movementState, isGrounded, position, firstPersonModule.MouseLook);

        FpcServerPositionDistributor.PreviouslySent[receiver.NetId][target.NetId] = syncData;
        canSee = !isInvisible;
        return syncData;
    }
}

public enum InvisibleMode
{
    /// <summary>
    /// The Player is Visible for everyone
    /// </summary>
    None,
    /// <summary>
    /// The Player is only visual Invisible but SCP-079, SCP-096 and SCP-939 are still able to scan/feel/hear them
    /// </summary>
    Visual,
    /// <summary>
    /// The Player is invisible for every living being but Spectator can see them
    /// </summary>
    Alive,
    /// <summary>
    /// The Player can only be seen by Spectators and can't trigger SCP-173/SCP-096 or teslas
    /// </summary>
    Ghost,
    /// <summary>
    /// The Player is invisible for all that doesn't have the synapse.see.invisible permission
    /// </summary>
    [Obsolete("NOT SUPOORTED FOR NOW")]
    Admin,
    /// <summary>
    /// No one can see the Player except the Player himself
    /// </summary>
    Full
}
public class SendDataPlayerEventArgs : IPlayerEvent, IExiledEvent, IDeniableEvent
{
    public SendDataPlayerEventArgs(Player player, Player playerToSee)
    {
        Player = player;
        PlayerToSee = playerToSee;
    }

    /// <summary>
    /// The player looking.
    /// </summary>
    public Player Player { get; private set; }

    /// <summary>
    /// Allowed = the player can see <see cref="PlayerToSee"/> (it was the reverse before).
    /// </summary>
    bool IDeniableEvent.IsAllowed { get => !IsInvisible; set => IsInvisible = !value; }

    public Player PlayerToSee { get; private set; }

    internal void Reset(Player player, Player playerToSee)
    {
        Player = player;
        PlayerToSee = playerToSee;
    }

    public PlayerMovementState MovementState { get; set; }

    public bool IsGrounded { get; set; }

    public bool IsInvisible { get; set; }

    public Vector3 Position { get; set; }
}
