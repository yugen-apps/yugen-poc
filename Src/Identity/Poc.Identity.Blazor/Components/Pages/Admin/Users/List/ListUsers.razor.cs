using MudBlazor;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using Yugen.Common.Identity.Core.Features.Users.DTOs;
using Yugen.Common.Identity.Core.Features.Users.Mappers;
using Yugen.Common.Identity.Core.Features.Users.Services;

namespace Poc.Identity.Blazor.Components.Pages.Admin.Users.List;

public partial class ListUsers
{
    private readonly IUserService _userService;
    private MudDataGrid<UserDto>? _dataGrid;
    private string? _searchString = null;

    public ListUsers(IUserService userService)
    {
        _userService = userService;
    }

    protected override async Task OnInitializedAsync()
    {
        await base.OnInitializedAsync();
    }

    private async Task<GridData<UserDto>> ServerReload(GridState<UserDto> state, CancellationToken cancellationToken)
    {
        List<UserDto> usersDto = [];
        var totalItems = 0;

        var result = await _userService.LoadUsersFromDatabaseAsync(cancellationToken);
        if (result != null)
        {
            usersDto = result.ToUsersDto();
            totalItems = usersDto.Count;
        }

        return new GridData<UserDto>
        {
            Items = usersDto,
            TotalItems = totalItems
        };
    }

    private Task OnSearch(string text)
    {
        _searchString = text;
        return _dataGrid?.ReloadServerData() ?? Task.CompletedTask;
    }
}
