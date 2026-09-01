using System.Threading;
using System.Threading.Tasks;
using Microsoft.Extensions.Logging;
using Poc.Identity.Application.Features.Helpers.Commands;
using Spectre.Console;
using Spectre.Console.Cli;
using Yugen.Common.Persistence.Cqrs;
using Yugen.Common.Spectre.Extensions;

namespace Poc.Identity.WorkerService.Commands;

public class CanConnect : AsyncCommand
{
    private readonly IAnsiConsole _console;
    private readonly ICommandHandler<CanConnectCommand> _canConnect;
    private readonly ILogger<CanConnect> _logger;

    public CanConnect(
        IAnsiConsole console,
        ICommandHandler<CanConnectCommand> canConnect,
        ILogger<CanConnect> logger)
    {
        _console = console;
        _canConnect = canConnect;
        _logger = logger;
    }

    public override async Task<int> ExecuteAsync(CommandContext commandContext, CancellationToken cancellationToken)
    {
        _console.WriteLine("CanConnect...");

        CanConnectCommand command = new();

        var result = await _canConnect.Handle(command, cancellationToken);

        _console.WriteLine($"CanConnect: {result.IsSuccess} ...");

        _console.PressAnyKey();

        return 0;
    }
}