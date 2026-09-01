using Microsoft.Extensions.Logging;
using Poc.Identity.Application.Features.ToDos.Commands;
using Poc.Identity.Application.Features.ToDos.DTOs;
using Poc.Identity.WorkerService.Helpers;
using Spectre.Console;
using Spectre.Console.Cli;
using System;
using System.Threading;
using System.Threading.Tasks;
using Yugen.Common.Persistence.Cqrs;
using Yugen.Common.Spectre.Extensions;

namespace Poc.Identity.WorkerService.Commands;

public class EditToDo : AsyncCommand
{
    private readonly IAnsiConsole _console;
    private readonly ICommandHandler<UpdateToDoCommand, ToDoDto> _updateToDo;
    private readonly ILogger<EditToDo> _logger;

    public EditToDo(
        IAnsiConsole console,
        ICommandHandler<UpdateToDoCommand, ToDoDto> updateToDo,
        ILogger<EditToDo> logger)
    {
        _console = console;
        _updateToDo = updateToDo;
        _logger = logger;
    }

    public override async Task<int> ExecuteAsync(CommandContext commandContext, CancellationToken cancellationToken)
    {
        _console.WriteLine("UpdateToDo...");

        var id = _console.Prompt(
            new TextPrompt<Guid>("Insert Id:"));

        var title = _console.Prompt(
            new TextPrompt<string>("Insert Title:"));

        // TODO: tenantId
        var tenantId = _console.Prompt(
            new TextPrompt<Guid?>("Insert TenantId:"));

        UpdateToDoCommand command = new(id, title);

        var result = await _updateToDo.Handle(command, cancellationToken);
        if (result.IsSuccess)
        {
            LogHelper.Log(_console, result);
        }

        _console.PressAnyKey();

        return 0;
    }
}
