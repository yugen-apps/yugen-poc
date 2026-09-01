namespace Poc.Identity.Blazor.Components.Layout;

public static class RouteConstants
{
    public const string Home = "/";
    public const string Error = "/Error";
    public const string NotFound = "/not-found";

    public static class Admin
    {
        private const string Base = "Admin";
        public const string Info = $"{Base}/Info";
        public const string Roles = $"{Base}/Roles";
        public const string Tenants = $"{Base}/Tenants";
        public const string Users = $"{Base}/Users";
    }

    public static class ToDo
    {
        private const string Base = "ToDo";
        public const string Add = $"{Base}/Add";
        public const string Edit = $"{Base}/Edit/{{Id:guid}}";
        public const string List = $"{Base}/List";
        public const string ListByTenants = $"{Base}/ListByTenants";
    }
}
