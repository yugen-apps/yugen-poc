using Poc.Shared.Delegates;
using Spectre.Console;
using Spectre.Console.Cli;
using System.Threading;
using System.Threading.Tasks;

namespace Poc.ConsoleApp.Commands;

public class DelegateCommand : AsyncCommand
{
    private readonly IAnsiConsole _console;
    private readonly DelegateService _delegateService;

    public DelegateCommand(
        IAnsiConsole console,
        DelegateService delegateService)
    {
        _console = console;
        _delegateService = delegateService;
    }

    public override async Task<int> ExecuteAsync(CommandContext commandContext, CancellationToken cancellationToken)
    {
        _delegateService.Action(() => _console.WriteLine("Test Action..."));
        _delegateService.Action(TestAction);

        _delegateService.Action((t) => _console.WriteLine($"Test Action: {t}..."), "text");
        _delegateService.Action(() => TestAction("text"));

        var result = _delegateService.Func(() => "a" + "b");
        _console.WriteLine($"Test Func: {result}...");

        result = _delegateService.Func(() => TestFunc("a" + "b"));
        _console.WriteLine($"Test Func: {result}...");

        _console.Prompt(
            new TextPrompt<string>("...")
                .AllowEmpty());

        return await Task.FromResult(0);
    }

    private void TestAction()
    {
        _console.WriteLine("Test Action...");
    }

    private void TestAction(string t)
    {
        _console.WriteLine($"Test Action: {t} ...");
    }

    private string TestFunc(string t)
    {
        return t;
    }
}