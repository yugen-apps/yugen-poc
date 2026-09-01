using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Components.Forms;
using MudBlazor;
using Poc.Identity.Application.Features.ToDos.Commands;
using Poc.Identity.Application.Features.ToDos.DTOs;
using Poc.Identity.Blazor.Components.Layout;
using Poc.Identity.Domain.Constants;
using System.Threading;
using System.Threading.Tasks;
using Yugen.Common.Identity.Core.Features.Users.Services;
using Yugen.Common.Persistence.Cqrs;

namespace Poc.Identity.Blazor.Components.Pages.ToDos.Add;

public partial class AddToDo
{
    private readonly ICommandHandler<AddToDoCommand, ToDoDto> _addToDo;
    private readonly NavigationManager _navigationManager;
    private readonly ISnackbar _snackbar;
    private readonly IUserService _userService;
    private readonly MudForm _contactForm = new();
    private readonly AddToDoForm _modelForm = new();
    private bool _saving = false;

    public AddToDo(
        ICommandHandler<AddToDoCommand, ToDoDto> addToDo,
        NavigationManager navigationManager,
        ISnackbar snackbar,
        IUserService userService)
    {
        _addToDo = addToDo;
        _navigationManager = navigationManager;
        _snackbar = snackbar;
        _userService = userService;
    }

    protected override void OnInitialized()
    {
        _modelForm.TenantId = _userService.UserProfileState.Tenant?.Id;
        base.OnInitialized();
    }

    private void OnCancel()
    {
        _navigationManager.NavigateTo(RouteConstants.ToDo.List);
    }

    private async Task OnValidSubmit(EditContext context)
    {
        try
        {
            _saving = true;
            await _contactForm.ValidateAsync();
            if (!_contactForm.IsValid)
            {
                return;
            }

            var result = await _addToDo.Handle(new(_modelForm.Title, _modelForm.TenantId), CancellationToken.None);
            if (result.IsSuccess)
            {
                _snackbar.Add(StringConstants.SaveDialog.Success, Severity.Info);
                _navigationManager.NavigateTo(RouteConstants.ToDo.List);

            }
            else
            {
                _snackbar.Add(StringConstants.SaveDialog.Fail, Severity.Error);
            }
        }
        finally
        {
            _saving = false;
        }
    }
}
