using PlayerRoles;

namespace ToolForExiled;

/// <summary>
/// Format of 1.4 (vanilla factions only), kept for the plugins and configs made with it.
/// New code: <see cref="Wave.AchievementInfo"/>.
/// </summary>
public record struct AchievementInfo(Faction Faction, int Influence, int Token)
{
    public static AchievementInfo CreateDefault() => new(Faction.FoundationStaff, 0, 0);

    public void GiveAchievement() => ((Wave.AchievementInfo)this).GiveAchievement();

    public static implicit operator Wave.AchievementInfo(AchievementInfo info)
        => new(info.Faction, info.Influence, info.Token);
}
