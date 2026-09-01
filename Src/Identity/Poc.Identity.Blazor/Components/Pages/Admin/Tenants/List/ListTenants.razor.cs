using MudBlazor;
using Poc.Identity.Application.Features.Tenants.Queries;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using Yugen.Common.Identity.Core.Features.Tenants.DTOs;
using Yugen.Common.Persistence.Cqrs;

namespace Poc.Identity.Blazor.Components.Pages.Admin.Tenants.List;

public partial class ListTenants
{
    private readonly IQueryHandler<ListTenantsQuery, List<TenantDto>> _listTenants;
    private MudDataGrid<TenantDto>? _dataGrid;
    private string? _searchString = null;

    public ListTenants(IQueryHandler<ListTenantsQuery, List<TenantDto>> listTenants)
    {
        _listTenants = listTenants;
    }

    private async Task<GridData<TenantDto>> ServerReload(GridState<TenantDto> state, CancellationToken token)
    {
        List<TenantDto> items = [];
        var totalItems = 0;

        var result = await _listTenants.Handle(new ListTenantsQuery(), CancellationToken.None);
        if (result.IsSuccess)
        {
            items = result.Value;
            totalItems = items.Count;
        }

        return new GridData<TenantDto>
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
