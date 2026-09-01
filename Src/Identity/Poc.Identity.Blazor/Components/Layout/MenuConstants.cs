using MudBlazor;
using System.Collections.Generic;
using Yugen.Common.Blazor.Navigation;

namespace Poc.Identity.Blazor.Components.Layout;

public static class MenuConstants
{
    public static List<MenuItem> Items =>
    [
        Home,
        ToDo,
        Admin
    ];

    public static MenuItem Home => new()
    {
        Href = RouteConstants.Home,
        Icon = Icons.Material.Filled.Home,
        Title = "Home"
    };

    public static MenuItem Admin => new()
    {
        Icon = Icons.Material.Filled.ListAlt,
        Policy = PermissionsConstants.Admin.Base,
        Title = "Admin",
        MenuSubItems = [
            new MenuItem
            {
                Href = RouteConstants.Admin.Tenants,
                Icon = Icons.Material.Filled.AccountBalance,
                Policy = PermissionsConstants.Admin.Tenants,
                Title = "Tenants"
            },
            new MenuItem
            {
                Href = RouteConstants.Admin.Roles,
                Icon = Icons.Material.Filled.AccountBalance,
                Policy = PermissionsConstants.Admin.Roles,
                Title = "Roles"
            },
            new MenuItem
            {
                Href = RouteConstants.Admin.Users,
                Icon = Icons.Material.Filled.AccountBalance,
                Policy = PermissionsConstants.Admin.Users,
                Title = "Users"
            },
            new MenuItem
            {
                Href = RouteConstants.Admin.Info,
                Icon = Icons.Material.Filled.Info,
                Policy = PermissionsConstants.Admin.Info,
                Title = "Info"
            }
       ]
    };

    public static MenuItem ToDo => new()
    {
        Icon = Icons.Material.Filled.ListAlt,
        Policy = PermissionsConstants.ToDo.Base,
        Title = "ToDo",
        MenuSubItems = [
            new MenuItem
            {
                Href = RouteConstants.ToDo.Add,
                Icon = Icons.Material.Filled.Checklist,
                Policy = PermissionsConstants.ToDo.Add,
                Title = "Add"
            },
            new MenuItem
            {
                Href = RouteConstants.ToDo.List,
                Icon = Icons.Material.Filled.Checklist,
                Policy = PermissionsConstants.ToDo.List,
                Title = "List"
            },
            new MenuItem
            {
                Href = RouteConstants.ToDo.ListByTenants,
                Icon = Icons.Material.Filled.Checklist,
                Policy = PermissionsConstants.ToDo.ListByTenants,
                Title = "ListByTenants"
            }
       ]
    };
}
