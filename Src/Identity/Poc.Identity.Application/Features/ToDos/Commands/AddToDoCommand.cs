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

public sealed record AddToDoCommand(string Title, Guid? TenantId) : ICommand<ToDoDto>;

public sealed class AddToDoCommandHandler : ICommandHandler<AddToDoCommand, ToDoDto>
{
    private readonly IApplicationDbContextFactory _dbContextFactory;

    public AddToDoCommandHandler(
        IApplicationDbContextFactory dbContextFactory)
    {
        _dbContextFactory = dbContextFactory;
    }

    public async Task<Result<ToDoDto>> Handle(AddToDoCommand command, CancellationToken cancellationToken)
    {
        await using var dbContext = await _dbContextFactory.CreateAsync(cancellationToken);

        ToDo toDo = new()
        {
            TenantId = command.TenantId,
            Title = command.Title,
        };

        var toDoEntityEntry = await dbContext
            .AddAsync(toDo);

        var result = await dbContext.SaveChangesAsync(cancellationToken);

        return result == 0 ?
            Result.Failure<ToDoDto>("Error") :
            Result.Success(toDoEntityEntry.Entity.ToToDoDto());
    }
}