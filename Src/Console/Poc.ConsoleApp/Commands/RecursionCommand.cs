using Poc.Shared.Recursion;
using Spectre.Console;
using Spectre.Console.Cli;
using System.Threading;
using System.Threading.Tasks;

namespace Poc.ConsoleApp.Commands;

public class RecursionCommand : AsyncCommand
{
    private readonly IAnsiConsole _console;
    private readonly RecursionService _recursionService;

    public RecursionCommand(
        IAnsiConsole console,
        RecursionService recursionService)
    {
        _console = console;
        _recursionService = recursionService;
    }

    public override async Task<int> ExecuteAsync(CommandContext commandContext, CancellationToken cancellationToken)
    {
        var result = _recursionService.Sum(3);
        _console.WriteLine($"Test RecursionService {result}...");

        _console.Prompt(
            new TextPrompt<string>("...")
                .AllowEmpty());

        return await Task.FromResult(0);
    }
}