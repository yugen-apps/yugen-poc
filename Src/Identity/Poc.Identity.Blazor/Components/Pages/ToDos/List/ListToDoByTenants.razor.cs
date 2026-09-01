using MudBlazor;
using Poc.Identity.Application.Features.ToDos.DTOs;
using Poc.Identity.Application.Features.ToDos.Queries;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using Yugen.Common.Identity.Core.Features.Users.Services;
using Yugen.Common.Persistence.Cqrs;

namespace Poc.Identity.Blazor.Components.Pages.ToDos.List;

public partial class ListToDoByTenants
{
    private readonly IQueryHandler<ListToDosByTenantQuery, List<ToDoDto>> _listToDosByTenant;
    private readonly IUserService _userService;
    private MudDataGrid<ToDoDto>? _dataGrid;
    private string? _searchString = null;

    public ListToDoByTenants(
        IQueryHandler<ListToDosByTenantQuery, List<ToDoDto>> listToDosByTenant,
        IUserService userService)
    {
        _listToDosByTenant = listToDosByTenant;
        _userService = userService;
    }

    private async Task<GridData<ToDoDto>> ServerReload(GridState<ToDoDto> state, CancellationToken token)
    {
        List<ToDoDto> items = [];
        var totalItems = 0;

        var result = await _listToDosByTenant.Handle(new ListToDosByTenantQuery(_userService.UserProfileState?.Tenant?.Id), CancellationToken.None);
        if (result.IsSuccess)
        {
            items = result.Value;
            totalItems = items.Count;
        }

        return new GridData<ToDoDto>
        {
            Items = items,
            TotalItems = totalItems
        };
    }

    private Task OnSearch(string text)
    {
        _searchString = text;
        return _dataGrid?.ReloadServerData() ?? Task.CompletedTask;
    }
}
