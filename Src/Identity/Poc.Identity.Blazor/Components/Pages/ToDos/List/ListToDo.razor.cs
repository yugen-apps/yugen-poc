using MudBlazor;
using Poc.Identity.Application.Features.ToDos.Commands;
using Poc.Identity.Application.Features.ToDos.DTOs;
using Poc.Identity.Application.Features.ToDos.Queries;
using Poc.Identity.Domain.Constants;
using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using Yugen.Common.Persistence.Cqrs;

namespace Poc.Identity.Blazor.Components.Pages.ToDos.List;

public partial class ListToDo
{
    private readonly IDialogService _dialogService;
    private readonly ISnackbar _snackbar;
    private readonly ICommandHandler<DeleteToDoCommand> _deleteToDo;
    private readonly ICommandHandler<DeleteHardToDoCommand> _hardDeleteToDo;
    private readonly IQueryHandler<ListToDosQuery, List<ToDoDto>> _listToDos;
    private MudDataGrid<ToDoDto>? _dataGrid;
    private string? _searchString = null;

    public ListToDo(
        IDialogService dialogService,
        ISnackbar snackbar,
        ICommandHandler<DeleteToDoCommand> deleteToDo,
        ICommandHandler<DeleteHardToDoCommand> hardDeleteToDo,
        IQueryHandler<ListToDosQuery, List<ToDoDto>> listToDos)
    {
        _dialogService = dialogService;
        _snackbar = snackbar;
        _deleteToDo = deleteToDo;
        _hardDeleteToDo = hardDeleteToDo;
        _listToDos = listToDos;
    }

    private async Task<GridData<ToDoDto>> ServerReload(GridState<ToDoDto> state, CancellationToken token)
    {
        List<ToDoDto> items = [];
        var totalItems = 0;

        var result = await _listToDos.Handle(new ListToDosQuery(), CancellationToken.None);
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

    private async Task OnDeleteClicked(Guid id)
    {
        var dialogResult = await _dialogService.ShowMessageBoxAsync(
            StringConstants.DeleteDialog.Title,
            StringConstants.DeleteDialog.Message,
            StringConstants.Yes,
            StringConstants.No);
        if (dialogResult != true)
        {
            return;
        }

        var result = await _deleteToDo.Handle(new DeleteToDoCommand(id), CancellationToken.None);
        if (!result.IsSuccess)
        {
            _snackbar.Add(StringConstants.DeleteDialog.Fail, Severity.Error);
            return;
        }

        _snackbar.Add(StringConstants.DeleteDialog.Success, Severity.Info);
        _dataGrid?.ReloadServerData();
    }

    private async Task OnHardDeleteClicked(Guid id)
    {
        var dialogResult = await _dialogService.ShowMessageBoxAsync(
            StringConstants.DeleteDialog.Title,
            StringConstants.DeleteDialog.Message,
            StringConstants.Yes,
            StringConstants.No);
        if (dialogResult != true)
        {
            return;
        }

        var result = await _hardDeleteToDo.Handle(new DeleteHardToDoCommand(id), CancellationToken.None);
        if (!result.IsSuccess)
        {
            _snackbar.Add(StringConstants.DeleteDialog.Fail, Severity.Error);
            return;
        }

        _snackbar.Add(StringConstants.DeleteDialog.Success, Severity.Info);
        _dataGrid?.ReloadServerData();
    }

    private Task OnSearch(string text)
    {
        _searchString = text;
        return _dataGrid?.ReloadServerData() ?? Task.CompletedTask;
    }
}
