using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Poc.Identity.Domain.Entities;
using Yugen.Common.Persistence;
using Yugen.Common.Persistence.Cqrs;
using Yugen.Common.Core.Models;
using Poc.Identity.Application.Features.ToDos.DTOs;
using Poc.Identity.Application.Features.ToDos.Mappers;

namespace Poc.Identity.Application.Features.ToDos.Queries;

public sealed record GetAllToDosQuery : IQuery<List<ToDoDto>>;

public sealed class GetAllToDosQueryHandler : IQueryHandler<GetAllToDosQuery, List<ToDoDto>>
{
    private readonly IApplicationDbContextFactory _dbContextFactory;

    public GetAllToDosQueryHandler(IApplicationDbContextFactory dbContextFactory)
    {
        _dbContextFactory = dbContextFactory;
    }

    public async Task<Result<List<ToDoDto>>> Handle(GetAllToDosQuery query, CancellationToken cancellationToken)
    {
        await using var dbContext = await _dbContextFactory.CreateAsync(cancellationToken);

        var tenantsDto = await ToDoMapper.ToToDosDto(dbContext
                .Set<ToDo>()
                .AsNoTracking())
            .ToListAsync(cancellationToken);

        return Result.Success(tenantsDto);
    }
}
