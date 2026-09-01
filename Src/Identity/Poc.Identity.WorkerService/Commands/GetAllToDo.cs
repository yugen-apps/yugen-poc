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

public class GetAllToDo : AsyncCommand
{
    private readonly IAnsiConsole _console;
    private readonly IQueryHandler<GetAllToDosQuery, List<ToDoDto>> _handler;
    private readonly ILogger<GetAllToDo> _logger;

    public GetAllToDo(
        IAnsiConsole console,
        IQueryHandler<GetAllToDosQuery, List<ToDoDto>> handler,
        ILogger<GetAllToDo> logger)
    {
        _console = console;
        _handler = handler;
        _logger = logger;
    }

    public override async Task<int> ExecuteAsync(CommandContext commandContext, CancellationToken cancellationToken)
    {
        _console.WriteLine("GetAllToDo...");

        GetAllToDosQuery query = new();

        var result = await _handler.Handle(query, cancellationToken);
        if (result.IsSuccess)
        {
            LogHelper.Log(_console, result);
        }

        _console.PressAnyKey();

        return 0;
    }
}
