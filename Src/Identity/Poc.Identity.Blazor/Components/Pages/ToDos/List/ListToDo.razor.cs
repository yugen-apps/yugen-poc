using Poc.Identity.Application.Features.ToDos.DTOs;
using Poc.Identity.Application.Features.ToDos.Queries;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using Yugen.Common.Identity.Core.Features.Users.Services;
using Yugen.Common.Persistence.Cqrs;

namespace Poc.Identity.Blazor.Components.Pages.ToDos.List;

public partial class ListToDo
{
    private readonly IQueryHandler<GetAllToDosQuery, List<ToDoDto>> _allHandler;
    private readonly IUserService _userService;
    private List<ToDoDto> allToDosDto = [];

    public ListToDo(
        IQueryHandler<GetAllToDosQuery, List<ToDoDto>> allHandler,
        IUserService userService)
    {
        _allHandler = allHandler;
        _userService = userService;
    }

    protected override async Task OnInitializedAsync()
    {
        var result = await _allHandler.Handle(new GetAllToDosQuery(), CancellationToken.None);
        if (result.IsSuccess)
        {
            allToDosDto = result.Value;
        }

        await base.OnInitializedAsync();
    }
}
