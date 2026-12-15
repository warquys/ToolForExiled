using NorthwoodLib.Pools;
using PlayerRoles;
using Respawning;
using Respawning.Waves;
using ToolForExiled.Wave;

namespace RespawnReplacer;

[HarmonyPatch]
public static class PatchWaveSync
{
    // Only the custom waves: clients do not know them. The vanilla ones keep their sync (respawn timer).
    [HarmonyPatch(typeof(WaveUpdateMessage), nameof(WaveUpdateMessage.ServerSendUpdate))]
    [HarmonyPrefix]
    public static bool NoSync(SpawnableWaveBase wave) => wave is not IVtCustomWave;
   
    // Do not CALL THE FUKING EXILED EVENT for safty
    [HarmonyPatch(typeof(WaveSpawner), nameof(WaveSpawner.SpawnWave))]
    [HarmonyPrefix]
    public static bool SpawnWave(SpawnableWaveBase wave, ref List<ReferenceHub> __result)
    {
        if (wave is not IVtCustomWave vtCustomWave)
            return true;

        List<ReferenceHub> list = ListPool<ReferenceHub>.Shared.Rent();
        try
        {
            Team spawnableTeam = wave.TargetFaction.GetSpawnableTeam();
            int maxWaveSize = wave.MaxWaveSize;
            ReferenceHub[] availablePlayers = WaveSpawner.GetAvailablePlayers(spawnableTeam, maxWaveSize, wave.RandomizeRoleAssignment);
            int num = Mathf.Min(availablePlayers.Length, maxWaveSize);
            if (num <= 0)
            {
                __result = list;
                return false;
            }
            vtCustomWave.GenerateUnit();

            for (int i = 0; i < num; i++)
                list.Add(availablePlayers[i]);
            vtCustomWave.SpawnPlayer(list);

            // 14.2 : l'annonce reçoit les joueurs apparus (comme WaveSpawner.SpawnWave).
            if (wave is IAnnouncedWave announcedWave)
                announcedWave.Announcement.PlayAnnouncement(list, announcedWave);
        }
        catch (Exception e)
        {
            Log.Error($"Spawing {vtCustomWave.GetType().FullName}: " + e);
            return false;
        }
        __result = list;
        return false;
    }
}