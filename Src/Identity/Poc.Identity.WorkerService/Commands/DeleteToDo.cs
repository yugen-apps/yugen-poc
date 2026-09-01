using System;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.Extensions.Logging;
using Poc.Identity.Application.Features.ToDos.Commands;
using Spectre.Console;
using Spectre.Console.Cli;
using Yugen.Common.Persistence.Cqrs;
using Yugen.Common.Spectre.Extensions;

namespace Poc.Identity.WorkerService.Commands;

public class DeleteToDo : AsyncCommand
{
    private readonly IAnsiConsole _console;
    private readonly ICommandHandler<DeleteToDoCommand> _deleteToDo;
    private readonly ILogger<DeleteToDo> _logger;

    public DeleteToDo(
        IAnsiConsole console,
        ICommandHandler<DeleteToDoCommand> deleteToDo,
        ILogger<DeleteToDo> logger)
    {
        _console = console;
        _deleteToDo = deleteToDo;
        _logger = logger;
    }

    public override async Task<int> ExecuteAsync(CommandContext commandContext, CancellationToken cancellationToken)
    {
        _console.WriteLine("DeleteToDo...");

        var id = _console.Prompt(
            new TextPrompt<Guid>("Insert Id:"));

        DeleteToDoCommand command = new(id);

        var result = await _deleteToDo.Handle(command, cancellationToken);

        _console.WriteLine($"IsSuccess...{result.IsSuccess}");

        _console.PressAnyKey();

        return 0;
    }
}
