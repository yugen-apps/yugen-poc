using System.Linq;
using Poc.Identity.Application.Features.ToDos.DTOs;
using Poc.Identity.Domain.Entities;
using Riok.Mapperly.Abstractions;

namespace Poc.Identity.Application.Features.ToDos.Mappers;

[Mapper]
public static partial class ToDoMapper
{
    [MapperIgnoreSource(nameof(ToDo.Tenant))]
    [MapperIgnoreSource(nameof(ToDo.CreatedById))]
    [MapperIgnoreSource(nameof(ToDo.ModifiedById))]
    [MapperIgnoreSource(nameof(ToDo.DeletedBy))]
    [MapperIgnoreSource(nameof(ToDo.DeletedById))]
    public static partial ToDoDto ToToDoDto(this ToDo toDo);

    public static partial IQueryable<ToDoDto> ToToDosDto(this IQueryable<ToDo> toDo);
}