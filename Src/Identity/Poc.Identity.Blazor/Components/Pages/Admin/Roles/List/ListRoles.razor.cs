using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using MudBlazor;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Yugen.Common.Identity.Core.Features.Roles.Mappers;
using Yugen.Common.Identity.Core.Roles.DTOs;
using Yugen.Common.Identity.Domain.Entities;

namespace Poc.Identity.Blazor.Components.Pages.Admin.Roles.List;

public partial class ListRoles
{
    private readonly RoleManager<ApplicationRole> _roleManager;
    private MudDataGrid<RoleDto>? _dataGrid;
    private string? _searchString = null;

    public ListRoles(RoleManager<ApplicationRole> roleManager)
    {
        _roleManager = roleManager;
    }

    protected override async Task OnInitializedAsync()
    {
        await base.OnInitializedAsync();
    }

    private async Task<GridData<RoleDto>> ServerReload(GridState<RoleDto> state, CancellationToken token)
    {
        List<RoleDto> rolesDto = [];
        var totalItems = 0;

        var result = await _roleManager.Roles
            .Include(r => r.RoleClaims)
            .Include(r => r.UserRoles)
            .ToListAsync();

        if (result != null)
        {
            rolesDto = result.ToRolesDto();
            totalItems = rolesDto.Count;
        }

        return new GridData<RoleDto>
        {
            Items = rolesDto,
            TotalItems = totalItems
        };
    }

    private Task OnSearch(string text)
    {
        _searchString = text;
        return _dataGrid?.ReloadServerData() ?? Task.CompletedTask;
    }
}
