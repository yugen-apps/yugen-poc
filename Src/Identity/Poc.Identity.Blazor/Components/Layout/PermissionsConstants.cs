using Poc.Identity.Domain.Constants;

namespace Poc.Identity.Blazor.Components.Layout;

public static class PermissionsConstants
{
    public static class Admin
    {
        public const string Base = PolicyConstants.SuperAdmin;
        public const string Info = PolicyConstants.SuperAdmin;
        public const string Roles = PolicyConstants.SuperAdmin;
        public const string Tenants = PolicyConstants.SuperAdmin;
        public const string Users = PolicyConstants.SuperAdmin;
    }

    public static class ToDo
    {
        public const string Base = PolicyConstants.User;
        public const string Add = PolicyConstants.User;
        public const string Edit = PolicyConstants.User;
        public const string List = PolicyConstants.SuperAdmin;
        public const string ListByTenants = PolicyConstants.User;
    }
}