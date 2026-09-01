using Riok.Mapperly.Abstractions;
using System.Collections.Generic;
using Yugen.Common.Identity.Core.Features.Roles.DTOs;
using Yugen.Common.Identity.Domain.Entities;

namespace Yugen.Common.Identity.Core.Features.Roles.Mappers;

[Mapper]
public static partial class RoleMapper
{
    [MapperIgnoreSource(nameof(ApplicationRole.RoleClaims))]
    [MapperIgnoreSource(nameof(ApplicationRole.NormalizedName))]
    [MapperIgnoreSource(nameof(ApplicationRole.ConcurrencyStamp))]
    [MapperIgnoreSource(nameof(ApplicationRole.UserRoles))]
    public static partial RoleDto ToRoleDto(this ApplicationRole applicationRole);

    public static partial List<RoleDto> ToRolesDto(this List<ApplicationRole> applicationRoles);

}