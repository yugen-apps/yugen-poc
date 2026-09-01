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
    private readonly IQueryHandler<GetAllTenantsQuery, List<TenantDto>> _handler;
    private MudDataGrid<TenantDto>? _dataGrid;
    private string? _searchString = null;

    public ListTenants(IQueryHandler<GetAllTenantsQuery, List<TenantDto>> handler)
    {
        _handler = handler;
    }

    protected override async Task OnInitializedAsync()
    {
        await base.OnInitializedAsync();
    }

    private async Task<GridData<TenantDto>> ServerReload(GridState<TenantDto> state, CancellationToken token)
    {
        List<TenantDto> tenantsDto = [];
        var totalItems = 0;

        var result = await _handler.Handle(new GetAllTenantsQuery(), CancellationToken.None);
        if (result.IsSuccess)
        {
            tenantsDto = result.Value;
            totalItems = tenantsDto.Count;
        }

        return new GridData<TenantDto>
        {
            Items = tenantsDto,
            TotalItems = totalItems
        };
    }

    private Task OnSearch(string text)
    {
        _searchString = text;
        return _dataGrid?.ReloadServerData() ?? Task.CompletedTask;
    }
}
