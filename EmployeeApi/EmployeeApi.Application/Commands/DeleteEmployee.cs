using EmployeeApi.Application.Result;
using MediatR;

namespace EmployeeApi.Application.Commands;

public sealed record DeleteEmployee(int Id) : IRequest<OperationResult>;

public sealed class DeleteEmployeeHandler(IEmployeeStore store)
    : IRequestHandler<DeleteEmployee, OperationResult>
{
    public async Task<OperationResult> Handle(DeleteEmployee request, CancellationToken ct)
    {
        var employee = await store.FindAsync(request.Id, ct);
        if (employee is null) return OperationResult.NotFound;

        store.Remove(employee);
        await store.SaveAsync(ct);
        return OperationResult.Success;
    }
}
