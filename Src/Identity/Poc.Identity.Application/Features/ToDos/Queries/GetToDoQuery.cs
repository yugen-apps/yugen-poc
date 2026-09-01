using Poc.Identity.Application.Features.ToDos.DTOs;
using Poc.Identity.Application.Features.ToDos.Mappers;
using Poc.Identity.Domain.Entities;
using System;
using System.Threading;
using System.Threading.Tasks;
using Yugen.Common.Core.Models;
using Yugen.Common.Persistence;
using Yugen.Common.Persistence.Cqrs;

namespace Poc.Identity.Application.Features.ToDos.Queries;

public sealed record GetToDoQuery(Guid Id) : IQuery<ToDoDto>;

public sealed class GetToDoQueryHandler : IQueryHandler<GetToDoQuery, ToDoDto>
{
    // private IDbContext _dbContext;
    private readonly IApplicationDbContextFactory _dbContextFactory;

    public GetToDoQueryHandler(
        // IDbContext dbContext, 
        IApplicationDbContextFactory dbContextFactory)
    {
        // _dbContext = dbContext;
        _dbContextFactory = dbContextFactory;
    }

    public async Task<Result<ToDoDto>> Handle(GetToDoQuery command, CancellationToken cancellationToken)
    {
        await using var dbContext = await _dbContextFactory.CreateAsync(cancellationToken);

        var result = await dbContext
            .GetBydIdAsync<ToDo>(command.Id);

        //ToDo? toDo = await _dbContext
        //	.Set<ToDo>()
        //	.SingleOrDefaultAsync(
        //		t => t.Id == command.id,
        //		cancellationToken);

        return result is null ?
            Result.Failure<ToDoDto>("Error") :
            Result.Success(result.ToToDoDto());
    }
}