using System;
using System.Collections.Generic;
using Yugen.Common.Identity.Core.Features.Roles.DTOs;
using Yugen.Common.Identity.Core.Features.Tenants.DTOs;

namespace Yugen.Common.Identity.Core.Features.Users.States;

public class UserState
{
    public Guid Id { get; set; }

    public string? Avatar { get; set; }
    public string? UserName { get; set; }
    public string? Email { get; set; }

    public TenantDto? Tenant { get; set; }

    public List<TenantDto> AvailableTenants { get; set; } = [];

    public List<RoleDto> Roles { get; set; } = [];

    public void Set(UserState userState)
    {
        Id = userState.Id;
        Avatar = userState.Avatar;
        UserName = userState.UserName;
        Email = userState.Email;
        Tenant = userState.Tenant;
        AvailableTenants = userState.AvailableTenants;
        Roles = userState.Roles;
    }
}
