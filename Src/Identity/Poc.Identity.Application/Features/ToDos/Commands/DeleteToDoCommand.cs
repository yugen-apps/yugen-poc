using Poc.Identity.Application.Features.ToDos.DTOs;
using Poc.Identity.Domain.Entities;
using System;
using System.Threading;
using System.Threading.Tasks;
using Yugen.Common.Core.Models;
using Yugen.Common.Persistence;
using Yugen.Common.Persistence.Cqrs;

namespace Poc.Identity.Application.Features.ToDos.Commands;

public sealed record DeleteToDoCommand(Guid Id) : ICommand;

public sealed class DeleteToDoCommandHandler : ICommandHandler<DeleteToDoCommand>
{
    private readonly IApplicationDbContextFactory _dbContextFactory;

    public DeleteToDoCommandHandler(
        IApplicationDbContextFactory dbContextFactory)
    {
        _dbContextFactory = dbContextFactory;
    }

    public async Task<Result> Handle(DeleteToDoCommand command, CancellationToken cancellationToken)
    {
        await using var dbContext = await _dbContextFactory.CreateAsync(cancellationToken);

        var toDo = await dbContext
            .GetBydIdAsync<ToDo>(command.Id);

        if (toDo is null)
        {
            return Result.Failure<ToDoDto>("Error");
        }

        dbContext.DeleteAsync<ToDo>(toDo);

        var result = await dbContext.SaveChangesAsync(cancellationToken);

        return result == 0 ?
            Result.Failure("Error") :
            Result.Success();
    }
}