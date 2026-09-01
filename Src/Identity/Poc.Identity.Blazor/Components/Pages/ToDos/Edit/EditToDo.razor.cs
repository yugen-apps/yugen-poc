using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Components.Forms;
using MudBlazor;
using Poc.Identity.Application.Features.ToDos.Commands;
using Poc.Identity.Application.Features.ToDos.DTOs;
using Poc.Identity.Application.Features.ToDos.Queries;
using Poc.Identity.Blazor.Components.Layout;
using Poc.Identity.Domain.Constants;
using System;
using System.Threading;
using System.Threading.Tasks;
using Yugen.Common.Identity.Core.Features.Users.Services;
using Yugen.Common.Persistence.Cqrs;

namespace Poc.Identity.Blazor.Components.Pages.ToDos.Edit;

public partial class EditToDo
{
    private readonly ICommandHandler<UpdateToDoCommand, ToDoDto> _addToDo;
    private readonly IQueryHandler<GetToDoQuery, ToDoDto> _getToDo;
    private readonly NavigationManager _navigationManager;
    private readonly ISnackbar _snackbar;
    private readonly IUserService _userService;
    private readonly MudForm _contactForm = new();
    private readonly EditToDoForm _modelForm = new();
    private bool _saving = false;

    public EditToDo(
        ICommandHandler<UpdateToDoCommand, ToDoDto> addToDo,
        IQueryHandler<GetToDoQuery, ToDoDto> getToDo,
        NavigationManager navigationManager,
        ISnackbar snackbar,
        IUserService userService)
    {
        _addToDo = addToDo;
        _getToDo = getToDo;
        _navigationManager = navigationManager;
        _snackbar = snackbar;
        _userService = userService;
    }

    [Parameter]
    public Guid Id { get; set; }

    protected override async Task OnInitializedAsync()
    {
        _modelForm.TenantId = _userService.UserProfileState.Tenant?.Id;

        var result = await _getToDo.Handle(new GetToDoQuery(Id), CancellationToken.None);
        if (result.IsSuccess)
        {
            _modelForm.Id = result.Value.Id;
            _modelForm.TenantId = result.Value.TenantId;
            _modelForm.Title = result.Value.Title;
        }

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

            var result = await _addToDo.Handle(new(_modelForm.Id, _modelForm.Title, _modelForm.TenantId), CancellationToken.None);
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
