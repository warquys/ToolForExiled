using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Text;
using PlayerRoles;
using Respawning;
using Respawning.Waves;
using Respawning.Waves.Generic;

namespace ToolForExiled
{
    public struct AchievementInfo : IEquatable<AchievementInfo>
    {
        public AchievementInfo(Faction Faction, int Influence, int Token)
        {
            this.Faction = Faction;
            this.Influence = Influence;
            this.Token = Token;
        }

        public Faction Faction { get; set; }

        public int Influence { get; set; }

        public int Token { get; set; }

        public static AchievementInfo CreateDefault()
        {
            return new AchievementInfo(Faction.FoundationStaff, 0, 0);
        }

        public void GiveAchievement()
        {
            SpawnableWaveBase spawnWave;
            if (WaveManager.TryGet(this.Faction, out spawnWave))
            {
                ILimitedWave limited = spawnWave as ILimitedWave;
                if (limited != null)
                {
                    int num = this.Influence;
                    if (num <= 0)
                    {
                        if (num < 0)
                        {
                            FactionInfluenceManager.Remove(this.Faction, (float)(-(float)this.Influence));
                        }
                    }
                    else
                    {
                        FactionInfluenceManager.Add(this.Faction, (float)this.Influence);
                    }
                    num = this.Token;
                    if (num > 0)
                    {
                        limited.RespawnTokens += this.Token;
                        return;
                    }
                    if (num >= 0)
                    {
                        return;
                    }
                    limited.RespawnTokens = Math.Max(limited.RespawnTokens + this.Token, 0);
                }
            }
        }

        [CompilerGenerated]
        public override string ToString()
        {
            StringBuilder stringBuilder = new StringBuilder();
            stringBuilder.Append("AchievementInfo");
            stringBuilder.Append(" { ");
            if (this.PrintMembers(stringBuilder))
            {
                stringBuilder.Append(' ');
            }
            stringBuilder.Append('}');
            return stringBuilder.ToString();
        }

        [CompilerGenerated]
        private bool PrintMembers(StringBuilder builder)
        {
            builder.Append("Faction = ");
            builder.Append(this.Faction.ToString());
            builder.Append(", Influence = ");
            builder.Append(this.Influence.ToString());
            builder.Append(", Token = ");
            builder.Append(this.Token.ToString());
            return true;
        }

        [CompilerGenerated]
        public static bool operator !=(AchievementInfo left, AchievementInfo right)
        {
            return !(left == right);
        }

        [CompilerGenerated]
        public static bool operator ==(AchievementInfo left, AchievementInfo right)
        {
            return left.Equals(right);
        }

        [CompilerGenerated]
        public override int GetHashCode()
        {
            return (EqualityComparer<Faction>.Default.GetHashCode(this.Faction) * -1521134295 + EqualityComparer<int>.Default.GetHashCode(this.Influence)) * -1521134295 + EqualityComparer<int>.Default.GetHashCode(this.Token);
        }

        [CompilerGenerated]
        public override bool Equals(object obj)
        {
            return obj is AchievementInfo && this.Equals((AchievementInfo)obj);
        }

        [CompilerGenerated]
        public bool Equals(AchievementInfo other)
        {
            return EqualityComparer<Faction>.Default.Equals(this.Faction, other.Faction) && EqualityComparer<int>.Default.Equals(this.Influence, other.Influence) && EqualityComparer<int>.Default.Equals(this.Token, other.Token);
        }

        [CompilerGenerated]
        public void Deconstruct(out Faction Faction, out int Influence, out int Token)
        {
            Faction = this.Faction;
            Influence = this.Influence;
            Token = this.Token;
        }
    }
}
