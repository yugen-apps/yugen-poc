using Microsoft.AspNetCore.Mvc;
using Poc.Identity.Application.Features.ToDos.DTOs;
using Poc.Identity.Application.Features.ToDos.Queries;
using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using Yugen.Common.Persistence.Cqrs;

namespace Poc.Identity.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class ToDoController : ControllerBase
{
    private readonly IQueryHandler<ListToDosQuery, List<ToDoDto>> _listToDos;
    private readonly IQueryHandler<ListToDosByTenantQuery, List<ToDoDto>> _listToDosByTenant;

    public ToDoController(
        IQueryHandler<ListToDosQuery, List<ToDoDto>> listToDos,
        IQueryHandler<ListToDosByTenantQuery, List<ToDoDto>> listToDosByTenant)
    {
        _listToDos = listToDos;
        _listToDosByTenant = listToDosByTenant;
    }

    [HttpGet]
    //[HttpGet("[action]")]
    //[HttpGet("[action]/{id:int}")]
    public async Task<IActionResult> ListAsync()
    {
        var result = await _listToDos.Handle(new ListToDosQuery(), CancellationToken.None);

        return result.IsSuccess ?
            Ok(result.Value) :
            NotFound();
    }

    [HttpGet("{tenantId:guid}")]
    public async Task<IActionResult> GetAsync([FromRoute] Guid? tenantId)
    {
        // TODO: not secure
        // TODO: tenantId
        var result = await _listToDosByTenant.Handle(new ListToDosByTenantQuery(), CancellationToken.None);

        return result.IsSuccess ?
            Ok(result.Value) :
            NotFound();
    }

    //[HttpPost]
    //public async Task<IActionResult> AddAsync([FromBody] CreateCategoryInputDto input)
    //{
    //    Result<CategoryDto> result = await _categoryService.AddAsync(input, CancellationToken.None);

    //    return result.IsSuccess ?
    //        Ok(result.Value) :
    //        NotFound();
    //}

    //[HttpPut("{id}")]
    //public async Task<IActionResult> UpdateAsync(int id, UpdateCategoryInputDto input)
    //{
    //    //if (id != input.Id)
    //    //{
    //    //    return BadRequest();
    //    //}

    //    Result<CategoryDto> result = await _categoryService.UpdateAsync(id, input, CancellationToken.None);

    //    return result.IsSuccess ?
    //        Ok(result.Value) :
    //        NotFound();
    //}

    //[HttpDelete("{id}")]
    //public async Task<IActionResult> DeleteAsync([FromRoute] int id)
    //{
    //    Result<int> result = await _categoryService.DeleteAsync(id, CancellationToken.None);

    //    return result.IsSuccess ?
    //        Ok(result.Value) :
    //        NotFound();
    //}
}