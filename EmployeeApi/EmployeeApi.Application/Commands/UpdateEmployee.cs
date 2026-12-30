using EmployeeApi.Application.Result;
using MediatR;

namespace EmployeeApi.Application.Commands;

public sealed record UpdateEmployee(int Id, string? Fullname, string? Mobile)
    : IRequest<OperationResult>, IEmployeeFields;

public sealed class UpdateEmployeeHandler(IEmployeeStore store)
    : IRequestHandler<UpdateEmployee, OperationResult>
{
    public async Task<OperationResult> Handle(UpdateEmployee request, CancellationToken ct)
    {
        var employee = await store.FindAsync(request.Id, ct);
        if (employee is null) return OperationResult.NotFound;

        employee.Update(request.Fullname!, request.Mobile!);
        await store.SaveAsync(ct);
        return OperationResult.Success;
    }
}
