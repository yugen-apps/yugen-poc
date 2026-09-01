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

public sealed record ListToDosQuery : IQuery<List<ToDoDto>>;

public sealed class ListToDosQueryHandler : IQueryHandler<ListToDosQuery, List<ToDoDto>>
{
    private readonly IApplicationDbContextFactory _dbContextFactory;

    public ListToDosQueryHandler(IApplicationDbContextFactory dbContextFactory)
    {
        _dbContextFactory = dbContextFactory;
    }

    public async Task<Result<List<ToDoDto>>> Handle(ListToDosQuery query, CancellationToken cancellationToken)
    {
        await using var dbContext = await _dbContextFactory.CreateAsync(cancellationToken);

        var tenantsDto = await ToDoMapper.ToToDosDto(dbContext
                .Set<ToDo>()
                .AsNoTracking()
                .IgnoreQueryFilters())
            .ToListAsync(cancellationToken);

        return Result.Success(tenantsDto);
    }
}
