using System;
using System.Collections.Generic;
using System.Linq;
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

public sealed record ListToDosByTenantQuery(Guid? TenantId) : IQuery<List<ToDoDto>>;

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
                .Where(x => x.TenantId == query.TenantId)
                .AsNoTracking())
            .ToListAsync(cancellationToken);

        return Result.Success(tenantsDto);
    }
}
