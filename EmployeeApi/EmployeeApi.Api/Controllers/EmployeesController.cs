using EmployeeApi.Application.Commands;
using EmployeeApi.Application.Queries;
using EmployeeApi.Application.Result;
using EmployeeApi.Domain.Entities;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace EmployeeApi.Api.Controllers;

public sealed record EmployeeInput(string? Fullname, string? Mobile);

[ApiController]
[Route("api/employees")]
public sealed class EmployeesController(ISender sender) : ControllerBase
{
    [HttpGet]
    public async Task<ActionResult<Employee[]>> GetAll(CancellationToken ct)
        => Ok(await sender.Send(new ListEmployees(), ct));

    [HttpGet("{id:int:min(1)}")]
    public async Task<ActionResult<Employee>> GetById(int id, CancellationToken ct)
    {
        var employee = await sender.Send(new GetEmployee(id), ct);
        return employee is null ? NotFound() : Ok(employee);
    }

    [HttpPost]
    public async Task<ActionResult<Employee>> Create(EmployeeInput body, CancellationToken ct)
    {
        var employee = await sender.Send(new CreateEmployee(body.Fullname, body.Mobile), ct);
        return CreatedAtAction(nameof(GetById), new { id = employee.Id }, employee);
    }

    [HttpPut("{id:int:min(1)}")]
    public async Task<IActionResult> Update(int id, EmployeeInput body, CancellationToken ct)
    {
        var updated = await sender.Send(new UpdateEmployee(id, body.Fullname, body.Mobile), ct);
        return updated == OperationResult.Success ? NoContent() : NotFound();
    }

    [HttpDelete("{id:int:min(1)}")]
    public async Task<IActionResult> Delete(int id, CancellationToken ct)
    {
        var deleted = await sender.Send(new DeleteEmployee(id), ct);
        return deleted == OperationResult.Success ? NoContent() : NotFound();
    }
}
