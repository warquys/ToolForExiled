using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using Exiled.API.Features;
using Exiled.CustomRoles.API.Features;

namespace ToolForExiled
{
    public static class CustomRoleExtension
    {
        public static bool HasCustomRole(this Player player)
        {
            return CustomRole.Registered.Any((CustomRole p) => p.Check(player));
        }

        public static bool IsValid(this IEnumerable<RoleInformation> roles, Player player, bool hasCustomRole)
        {
            return roles != null && roles.Any((RoleInformation p) => p.IsValid(player, new bool?(hasCustomRole)));
        }

        public static bool IsValid(this IEnumerable<RoleInformation> roles, Player player)
        {
            return roles.IsValid(player, player.HasCustomRole());
        }

        public static bool IsValid(this IEnumerable<RoleInformation> roles, Player player, bool hasCustomRole, out RoleInformation role)
        {
            if (roles == null)
            {
                role = default(RoleInformation);
                return false;
            }
            role = roles.FirstOrDefault((RoleInformation p) => p.IsValid(player, new bool?(hasCustomRole)));
            return !role.Equals(default(RoleInformation));
        }

        public static bool IsValid(this IEnumerable<RoleInformation> roles, Player player, out RoleInformation role)
        {
            return roles.IsValid(player, player.HasCustomRole(), out role);
        }

        public static bool IsValid(this IRolesRestrained restrained, Player player, bool hasCustomRole)
        {
            return restrained.ValidRoles.IsValid(player, hasCustomRole);
        }

        public static bool IsValid(this IRolesRestrained restrained, Player player)
        {
            return restrained.ValidRoles.IsValid(player);
        }

        public static bool IsValid(this IRolesRestrained restrained, Player player, bool hasCustomRole, out RoleInformation role)
        {
            return restrained.ValidRoles.IsValid(player, hasCustomRole, out role);
        }

        public static bool IsValid(this IRolesRestrained restrained, Player player, out RoleInformation role)
        {
            return restrained.ValidRoles.IsValid(player, out role);
        }

        public static bool IsValid(this IRoleRestrained restrained, Player player, bool hasCustomRole)
        {
            return restrained.ValidRole.IsValid(player, new bool?(hasCustomRole));
        }

        public static bool FirstRolesValid<T>(this IEnumerable<T> restraineds, Player player, bool hasCustomRole, out T valid) where T : IRolesRestrained
        {
            if (restraineds == null)
            {
                valid = default(T);
                return false;
            }
            foreach (T restrained in restraineds)
            {
                if (restrained.IsValid(player, hasCustomRole))
                {
                    valid = restrained;
                    return true;
                }
            }
            valid = default(T);
            return false;
        }

        public static bool FirstRolesValid<T>(this IEnumerable<T> restraineds, Player player, out T valid) where T : IRolesRestrained
        {
            return restraineds.FirstRolesValid(player, player.HasCustomRole(), out valid);
        }

        public static bool FirstRolesValid<T>(this IEnumerable<T> restraineds, Player player, bool hasCustomRole, out T valid, out RoleInformation role) where T : IRolesRestrained
        {
            if (restraineds == null)
            {
                valid = default(T);
                role = default(RoleInformation);
                return false;
            }
            foreach (T restrained in restraineds)
            {
                if (restrained.IsValid(player, hasCustomRole, out role))
                {
                    valid = restrained;
                    return true;
                }
            }
            role = default(RoleInformation);
            valid = default(T);
            return false;
        }

        public static bool FirstRolesValid<T>(this IEnumerable<T> restraineds, Player player, out T valid, out RoleInformation role) where T : IRolesRestrained
        {
            return restraineds.FirstRolesValid(player, player.HasCustomRole(), out valid, out role);
        }

        public static bool FirstRoleValid<T>(this IEnumerable<T> restraineds, Player player, bool hasCustomRole, out T valid) where T : IRoleRestrained
        {
            if (restraineds == null)
            {
                valid = default(T);
                return false;
            }
            foreach (T restrained in restraineds)
            {
                if (restrained.IsValid(player, hasCustomRole))
                {
                    valid = restrained;
                    return true;
                }
            }
            valid = default(T);
            return false;
        }

        public static bool FirstRoleValid<T>(this IEnumerable<T> restraineds, Player player, out T valid) where T : IRoleRestrained
        {
            return restraineds.FirstRoleValid(player, player.HasCustomRole(), out valid);
        }

        public static bool FirstRoleValid<T>(this IEnumerable<T> restraineds, Player player, bool hasCustomRole, out T valid, out RoleInformation role) where T : IRoleRestrained
        {
            if (restraineds == null)
            {
                role = default(RoleInformation);
                valid = default(T);
                return false;
            }
            foreach (T restrained in restraineds)
            {
                if (restrained.IsValid(player, hasCustomRole))
                {
                    role = restrained.ValidRole;
                    valid = restrained;
                    return true;
                }
            }
            role = default(RoleInformation);
            valid = default(T);
            return false;
        }

        public static bool FirstRoleValid<T>(this IEnumerable<T> restraineds, Player player, out T valid, out RoleInformation role) where T : IRoleRestrained
        {
            return restraineds.FirstRoleValid(player, player.HasCustomRole(), out valid, out role);
        }

        public static string GetInvalidMessage(this IEnumerable<RoleInformation> validsRoles)
        {
            if (validsRoles == null)
            {
                return ToolForExiledPlugin.Instance.Translation.NoneAllowedRoles;
            }
            string message = ToolForExiledPlugin.Instance.Translation.AllowedRoles;
            IEnumerable<string> rolesNames = validsRoles.Select(role => GetName(role));
            ToolForExiledPlugin.Instance.IgnoreCaseReplaces<string>(ref message, "%role%", string.Join(", ", rolesNames));
            return message;
        }

        public static string GetInvalidMessage(this IRolesRestrained restrained)
        {
            return restrained.ValidRoles.GetInvalidMessage();
        }

        private static string GetName(RoleInformation role)
        {
            RoleName rowName = ToolForExiledPlugin.Instance.Translation.RoleName.FirstOrDefault(p => p.Role.Equals(role));
            if (rowName == null)
            {
                return string.Format("Config Name Not Defined ({0} {1})", role.RoleSystem, role.RoleId);
            }
            return rowName.NameNoSpace;
        }
    }
}
