using Poc.Identity.Application.Features.ToDos.DTOs;
using Poc.Identity.Application.Features.ToDos.Mappers;
using Poc.Identity.Domain.Entities;
using System;
using System.Threading;
using System.Threading.Tasks;
using Yugen.Common.Core.Models;
using Yugen.Common.Persistence;
using Yugen.Common.Persistence.Cqrs;

namespace Poc.Identity.Application.Features.ToDos.Commands;

public sealed record UpdateToDoCommand(Guid Id, string Title) : ICommand<ToDoDto>;

public sealed class UpdateToDoCommandHandler : ICommandHandler<UpdateToDoCommand, ToDoDto>
{
    // private IDbContext _dbContext;
    private readonly IApplicationDbContextFactory _dbContextFactory;

    public UpdateToDoCommandHandler(
        // IDbContext dbContext, 
        IApplicationDbContextFactory dbContextFactory)
    {
        // _dbContext = dbContext;
        _dbContextFactory = dbContextFactory;
    }

    public async Task<Result<ToDoDto>> Handle(UpdateToDoCommand command, CancellationToken cancellationToken)
    {
        await using var dbContext = await _dbContextFactory.CreateAsync(cancellationToken);

        var toDo = await dbContext
            .GetBydIdAsync<ToDo>(command.Id);

        if (toDo is null)
        {
            return Result.Failure<ToDoDto>("Error");
        }

        toDo.Title = command.Title;

        var result = await dbContext.SaveChangesAsync(cancellationToken);

        return result == 0 ?
            Result.Failure<ToDoDto>("Error") :
            Result.Success(toDo.ToToDoDto());
    }
}