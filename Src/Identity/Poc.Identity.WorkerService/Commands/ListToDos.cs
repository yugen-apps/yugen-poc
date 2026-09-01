using Microsoft.Extensions.Logging;
using Poc.Identity.Application.Features.ToDos.DTOs;
using Poc.Identity.Application.Features.ToDos.Queries;
using Poc.Identity.WorkerService.Helpers;
using Spectre.Console;
using Spectre.Console.Cli;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using Yugen.Common.Persistence.Cqrs;
using Yugen.Common.Spectre.Extensions;

namespace Poc.Identity.WorkerService.Commands;

public class ListToDos : AsyncCommand
{
    private readonly IAnsiConsole _console;
    private readonly IQueryHandler<ListToDosQuery, List<ToDoDto>> _listToDos;
    private readonly ILogger<ListToDos> _logger;

    public ListToDos(
        IAnsiConsole console,
        IQueryHandler<ListToDosQuery, List<ToDoDto>> listToDos,
        ILogger<ListToDos> logger)
    {
        _console = console;
        _listToDos = listToDos;
        _logger = logger;
    }

    public override async Task<int> ExecuteAsync(CommandContext commandContext, CancellationToken cancellationToken)
    {
        _console.WriteLine("GetAllToDo...");

        ListToDosQuery query = new();

        var result = await _listToDos.Handle(query, cancellationToken);
        if (result.IsSuccess)
        {
            LogHelper.Log(_console, result);
        }

        _console.PressAnyKey();

        return 0;
    }
}
