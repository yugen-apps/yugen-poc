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
    private readonly IQueryHandler<GetTenantToDosQuery, List<ToDoDto>> _tenantHandler;
    private readonly IUserService _userService;
    private List<ToDoDto> tenantToDosDto = [];

    public ListToDoByTenants(
        IQueryHandler<GetTenantToDosQuery, List<ToDoDto>> tenantHandler,
        IUserService userService)
    {
        _tenantHandler = tenantHandler;
        _userService = userService;
    }

    protected override async Task OnInitializedAsync()
    {
        var result2 = await _tenantHandler.Handle(new GetTenantToDosQuery(_userService.UserProfileState?.Tenant?.Id), CancellationToken.None);
        if (result2.IsSuccess)
        {
            tenantToDosDto = result2.Value;
        }

        await base.OnInitializedAsync();
    }
}
