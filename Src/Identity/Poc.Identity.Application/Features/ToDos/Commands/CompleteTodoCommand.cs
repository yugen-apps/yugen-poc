using System;
using System.Threading;
using System.Threading.Tasks;
using Poc.Identity.Domain.Entities;
using Yugen.Common.Persistence;
using Yugen.Common.Persistence.Cqrs;
using Yugen.Common.Core.Models;

namespace Poc.Identity.Application.Features.ToDos.Commands;

public sealed record CompleteTodoCommand(Guid Id) : ICommand;

public sealed class CompleteTodoCommandHandler : ICommandHandler<CompleteTodoCommand>
{
    // private IDbContext _dbContext;
    private readonly IApplicationDbContextFactory _dbContextFactory;
    //private readonly IDateTimeProvider dateTimeProvider;

    public CompleteTodoCommandHandler(
        // IDbContext dbContext, 
        IApplicationDbContextFactory dbContextFactory)
    {
        // _dbContext = dbContext;
        _dbContextFactory = dbContextFactory;
    }

    public async Task<Result> Handle(CompleteTodoCommand command, CancellationToken cancellationToken)
    {
        await using var dbContext = await _dbContextFactory.CreateAsync(cancellationToken);

        var toDo = await dbContext
            .GetBydIdAsync<ToDo>(command.Id);

        if (toDo is null)
        {
            return Result.Failure("Error");
        }

        toDo.IsCompleted = true;
        toDo.CompletedAt = DateTime.UtcNow;
        //toDo.CompletedAt = dateTimeProvider.UtcNow;

        var result = await dbContext.SaveChangesAsync(cancellationToken);

        return result == 0 ?
            Result.Failure("Error") :
            Result.Success();
    }
}