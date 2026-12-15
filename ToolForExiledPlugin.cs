#if SOUND_API_SUPPORTED
using SCPSLAudioApi.AudioCore;
#endif
using System.Text.RegularExpressions;
using Exiled.API.Extensions;
using MEC;
using PlayerRoles;
using UserSettings.ServerSpecific;
using System.Text;
using NorthwoodLib.Pools;

namespace ToolForExiled;

public class ToolForExiledPlugin : Plugin<ToolForExiledConfig, ToolForExiledTranslation>
{
    public const int IdForAudio = 840;

    public const string CommandConfigPermission = "ConfigHelp";

    public const string RoundRest_CoroutineTag = "kill_at_rest_(waitinforplayer)";

    public static ToolForExiledPlugin Instance 
    { 
        get; 
        private set; 
    }

    public Harmony Harmony { get; private set; }

    #region Plugin Info
    public override string Author => PluginInfo.PLUGIN_AUTHORS;
    public override string Name => PluginInfo.PLUGIN_NAME;
    public override string Prefix => PluginInfo.PLUGIN_GUID.ToSnakeCase();
    public override Version Version => new Version(PluginInfo.PLUGIN_VERSION);
    public override PluginPriority Priority => PluginPriority.Highest;
    #endregion

    public ToolForExiledPlugin()
    {
        Instance = this;
        Harmony = new Harmony(PluginInfo.PLUGIN_GUID);
    }

    public List<IRestable> Restables { get; } = [];

    public override void OnEnabled()
    {
        ServerEvents.WaitingForPlayers.Subscribe(Rest);
        PlayerEvents.Destroying.Subscribe(OnDestroying);
        Harmony.DEBUG = Config.Debug;
        Harmony.PatchAll();
        base.OnEnabled();
    }

    public override void OnDisabled()
    {
        ServerEvents.WaitingForPlayers.Unsubscribe(Rest);
        PlayerEvents.Destroying.Unsubscribe(OnDestroying);
        Harmony.UnpatchAll(Harmony.Id);
        base.OnDisabled();
    }

    private void OnDestroying(DestroyingEventArgs ev) => Extension.Forget(ev.Player);

    public void Rest()
    {
        Log.Debug("Rest, base on Waiting For Players");
        Timing.KillCoroutines(RoundRest_CoroutineTag);
        Restables.ForEach(p => p.Reset());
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
        if (role.RoleSystem == RoleTypeSystem.Vanila)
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

    public void CassieConvertRoleName(Player player, out string withoutSpace, out string withSpace)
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

    // NineTailedFoxAnnouncer a disparu en 14.2 : copie de son ConvertSCP.
    public static void ConvertSCP(RoleTypeId role, out string withoutSpace, out string withSpace)
    {
        if (!PlayerRoleLoader.TryGetRoleTemplate(role, out PlayerRoleBase roleBase))
        {
            withoutSpace = string.Empty;
            withSpace = string.Empty;
            return;
        }

        ConvertSCP(roleBase.RoleName, out withoutSpace, out withSpace);
    }

    public static void ConvertSCP(string roleName, out string withoutSpace, out string withSpace)
    {
        var parts = roleName.Split('-', '\0');
        if (parts.Length < 2)
        {
            Log.Error("Cassie role cannot be split by '-'. Possibly missing translation.");
            withoutSpace = "404";
            withSpace = "4 0 4";
            return;
        }

        withoutSpace = parts[1];
        StringBuilder builder = StringBuilderPool.Shared.Rent();
        foreach (char c in withoutSpace)
        {
            builder.Append(c);
            builder.Append(' ');
        }
        withSpace = StringBuilderPool.Shared.ToStringReturn(builder);
    }
}

public interface IRestable
{
    void Reset();
}
