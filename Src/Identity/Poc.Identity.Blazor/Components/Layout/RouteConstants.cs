namespace Poc.Identity.Blazor.Components.Layout;

public static class RouteConstants
{
    public const string Home = "/";
    public const string Error = "/Error";
    public const string NotFound = "/not-found";

    public static class Admin
    {
        public const string Base = "Admin";
        public const string Info = $"{Base}/Info";
        public const string Roles = $"{Base}/Roles";
        public const string Tenants = $"{Base}/Tenants";
        public const string Users = $"{Base}/Users";
    }

    public static class ToDo
    {
        public const string Base = "ToDo";
        public const string All = $"{Base}/All";
        public const string Tenants = $"{Base}/Tenants";
    }
}
