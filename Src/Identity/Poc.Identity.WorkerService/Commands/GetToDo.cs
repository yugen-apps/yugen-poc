using Microsoft.Extensions.Logging;
using Poc.Identity.Application.Features.ToDos.DTOs;
using Poc.Identity.Application.Features.ToDos.Queries;
using Poc.Identity.WorkerService.Helpers;
using Spectre.Console;
using Spectre.Console.Cli;
using System;
using System.Threading;
using System.Threading.Tasks;
using Yugen.Common.Persistence.Cqrs;
using Yugen.Common.Spectre.Extensions;

namespace Poc.Identity.WorkerService.Commands;

public class GetToDo : AsyncCommand
{
    private readonly IAnsiConsole _console;
    private readonly IQueryHandler<GetToDoQuery, ToDoDto> _getToDo;
    private readonly ILogger<GetToDo> _logger;

    public GetToDo(
        IAnsiConsole console,
        IQueryHandler<GetToDoQuery, ToDoDto> getToDo,
        ILogger<GetToDo> logger)
    {
        _console = console;
        _getToDo = getToDo;
        _logger = logger;
    }

    public override async Task<int> ExecuteAsync(CommandContext commandContext, CancellationToken cancellationToken)
    {
        _console.WriteLine("GetToDo...");

        var id = _console.Prompt(
            new TextPrompt<Guid>("Insert Id:"));

        GetToDoQuery query = new(id);

        var result = await _getToDo.Handle(query, cancellationToken);
        if (result.IsSuccess)
        {
            LogHelper.Log(_console, result);
        }

        _console.PressAnyKey();

        return 0;
    }
}
