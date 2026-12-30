using EmployeeApi.Domain.Entities;
using MediatR;

namespace EmployeeApi.Application.Queries;

public sealed record ListEmployees : IRequest<Employee[]>;
public sealed record GetEmployee(int Id) : IRequest<Employee?>;

public sealed class ListEmployeesHandler(IEmployeeStore store)
    : IRequestHandler<ListEmployees, Employee[]>
{
    public Task<Employee[]> Handle(ListEmployees request, CancellationToken ct)
        => store.ListAsync(ct);
}

public sealed class GetEmployeeHandler(IEmployeeStore store)
    : IRequestHandler<GetEmployee, Employee?>
{
    public Task<Employee?> Handle(GetEmployee request, CancellationToken ct)
        => store.FindAsync(request.Id, ct);
}
