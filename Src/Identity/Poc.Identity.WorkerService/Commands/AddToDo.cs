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

public class AddToDo : AsyncCommand
{
    private readonly IAnsiConsole _console;
    private readonly ICommandHandler<AddToDoCommand, ToDoDto> _addToDo;
    private readonly ILogger<AddToDo> _logger;

    public AddToDo(
        IAnsiConsole console,
        ICommandHandler<AddToDoCommand, ToDoDto> addToDo,
        ILogger<AddToDo> logger)
    {
        _console = console;
        _addToDo = addToDo;
        _logger = logger;

        //using var scope = _serviceProvider.CreateScope();
        //_categoryService = scope.ServiceProvider.GetRequiredService<ICategoryService>();
    }

    public override async Task<int> ExecuteAsync(CommandContext commandContext, CancellationToken cancellationToken)
    {
        _console.WriteLine("AddToDo...");

        var title = _console.Prompt(
            new TextPrompt<string>("Insert Title:"));

        // TODO: tenantId
        var tenantId = _console.Prompt(
            new TextPrompt<Guid?>("Insert TenantId:"));

        AddToDoCommand command = new(title);

        var result = await _addToDo.Handle(command, cancellationToken);
        if (result.IsSuccess)
        {
            LogHelper.Log(_console, result);
        }

        _console.PressAnyKey();

        return 0;
    }
}
