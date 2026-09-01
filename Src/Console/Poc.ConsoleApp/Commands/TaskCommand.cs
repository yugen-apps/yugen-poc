using Poc.Shared.Tasks;
using Spectre.Console;
using Spectre.Console.Cli;
using System.Threading;
using System.Threading.Tasks;

namespace Poc.ConsoleApp.Commands;

public class TaskCommand : AsyncCommand
{
    private readonly IAnsiConsole _console;
    private readonly TaskService _taskService;

    public TaskCommand(
        IAnsiConsole console,
        TaskService taskService)
    {
        _console = console;
        _taskService = taskService;
    }

    public override async Task<int> ExecuteAsync(CommandContext commandContext, CancellationToken cancellationToken)
    {
        _console.WriteLine("Test1...");
        await _taskService.Test1();

        _console.WriteLine("Test2...");
        await _taskService.Test2();

        _console.Prompt(
            new TextPrompt<string>("...")
                .AllowEmpty());

        return 0;
    }
}
