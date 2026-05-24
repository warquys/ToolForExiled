using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Text;
using Exiled.API.Enums;
using Exiled.API.Features;
using Exiled.CustomRoles.API;
using Exiled.CustomRoles.API.Features;
using PlayerRoles;

namespace ToolForExiled
{
    public struct RoleInformation : IEquatable<RoleInformation>
    {
        public RoleInformation(RoleTypeSystem RoleSystem, uint RoleId)
        {
            this.RoleSystem = RoleSystem;
            this.RoleId = RoleId;
        }

        public RoleTypeSystem RoleSystem { get; set; }

        public uint RoleId { get; set; }

        public static RoleInformation CreateDefault()
        {
            return new RoleInformation(RoleTypeSystem.Vanila, uint.MaxValue);
        }

        public RoleInformation(RoleTypeId roleTypeId)
        {
            this = new RoleInformation(RoleTypeSystem.Vanila, (uint)roleTypeId);
        }

        public void SetRole(Player player, params object[] complementaryInfo)
        {
            try
            {
                if (player.IsValid())
                {
                    Extractor<object> extractor = new Extractor<object>();
                    foreach (CustomRole customRole in player.GetCustomRoles())
                    {
                        customRole.RemoveRole(player);
                    }
                    RoleTypeSystem roleSystem = this.RoleSystem;
                    if (roleSystem != RoleTypeSystem.Vanila)
                    {
                        if (roleSystem == RoleTypeSystem.CustomRoleExiled)
                        {
                            CustomRole role;
                            if (!CustomRole.TryGet(this.RoleId, out role) || role == null)
                            {
                                Log.Warn(string.Format("Role {0} not found.", this.RoleId));
                            }
                            else
                            {
                                role.AddRole(player);
                            }
                        }
                    }
                    else
                    {
                        QueryResult<RoleSpawnFlags> roleSpawnFlag;
                        QueryResult<SpawnReason> spawnReason;
                        extractor.AddSource(complementaryInfo).AddExtraction<RoleSpawnFlags>(out roleSpawnFlag, RoleSpawnFlags.All, false).AddExtraction<SpawnReason>(out spawnReason, SpawnReason.ForceClass, false)
                            .Execute();
                        player.Role.Set((RoleTypeId)this.RoleId, spawnReason, roleSpawnFlag);
                    }
                }
            }
            catch (Exception)
            {
                Log.Error(string.Format("Exception raised when trying to set a role:\r\nType {0}\r\nId {1}", this.RoleSystem, this.RoleId));
                throw;
            }
        }

        public bool IsValid(Player player, bool? hasCustomRole = null)
        {
            if (!player.IsValid())
            {
                return false;
            }
            RoleTypeSystem roleSystem = this.RoleSystem;
            if (roleSystem != RoleTypeSystem.Vanila)
            {
                if (roleSystem == RoleTypeSystem.CustomRoleExiled)
                {
                    CustomRole role;
                    if (hasCustomRole.GetValueOrDefault(true) && CustomRole.TryGet(this.RoleId, out role) && role != null)
                    {
                        return role.Check(player);
                    }
                }
                return false;
            }
            return !hasCustomRole.GetValueOrDefault() && (hasCustomRole != null || !player.HasCustomRole()) && player.Role.Type >= RoleTypeId.Scp173 && (uint)player.Role.Type == this.RoleId;
        }

        public override string ToString()
        {
            return string.Format("{0}, {1}", this.RoleSystem, this.RoleId);
        }

        [CompilerGenerated]
        private bool PrintMembers(StringBuilder builder)
        {
            builder.Append("RoleSystem = ");
            builder.Append(this.RoleSystem.ToString());
            builder.Append(", RoleId = ");
            builder.Append(this.RoleId.ToString());
            return true;
        }

        [CompilerGenerated]
        public static bool operator !=(RoleInformation left, RoleInformation right)
        {
            return !(left == right);
        }

        [CompilerGenerated]
        public static bool operator ==(RoleInformation left, RoleInformation right)
        {
            return left.Equals(right);
        }

        [CompilerGenerated]
        public override int GetHashCode()
        {
            return EqualityComparer<RoleTypeSystem>.Default.GetHashCode(this.RoleSystem) * -1521134295 + EqualityComparer<uint>.Default.GetHashCode(this.RoleId);
        }

        [CompilerGenerated]
        public override bool Equals(object obj)
        {
            return obj is RoleInformation && this.Equals((RoleInformation)obj);
        }

        [CompilerGenerated]
        public bool Equals(RoleInformation other)
        {
            return EqualityComparer<RoleTypeSystem>.Default.Equals(this.RoleSystem, other.RoleSystem) && EqualityComparer<uint>.Default.Equals(this.RoleId, other.RoleId);
        }

        [CompilerGenerated]
        public void Deconstruct(out RoleTypeSystem RoleSystem, out uint RoleId)
        {
            RoleSystem = this.RoleSystem;
            RoleId = this.RoleId;
        }

        public const uint NONE_ID = 4294967295U;

        private enum KeepPosition
        {
            No,
            Yes
        }
    }
}
