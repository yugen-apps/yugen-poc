using Microsoft.EntityFrameworkCore;
using Poc.Identity.Application.Features.ToDos.DTOs;
using Poc.Identity.Application.Features.ToDos.Mappers;
using Poc.Identity.Domain.Entities;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Yugen.Common.Core.Models;
using Yugen.Common.Persistence;
using Yugen.Common.Persistence.Cqrs;

namespace Poc.Identity.Application.Features.ToDos.Queries;

public sealed record ListToDosByTenantQuery() : IQuery<List<ToDoDto>>;

public sealed class ListToDosByTenantQueryHandler : IQueryHandler<ListToDosByTenantQuery, List<ToDoDto>>
{
    private readonly IApplicationDbContextFactory _dbContextFactory;

    public ListToDosByTenantQueryHandler(IApplicationDbContextFactory dbContextFactory)
    {
        _dbContextFactory = dbContextFactory;
    }

    public async Task<Result<List<ToDoDto>>> Handle(ListToDosByTenantQuery query, CancellationToken cancellationToken)
    {
        await using var dbContext = await _dbContextFactory.CreateAsync(cancellationToken);

        var tenantsDto = await ToDoMapper.ToToDosDto(dbContext
                .Set<ToDo>()
                .AsNoTracking())
            .ToListAsync(cancellationToken);

        return Result.Success(tenantsDto);
    }
}
