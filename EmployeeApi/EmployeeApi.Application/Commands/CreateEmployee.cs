using EmployeeApi.Domain.Entities;
using MediatR;

namespace EmployeeApi.Application.Commands;

public interface IEmployeeFields
{
    string? Fullname { get; }
    string? Mobile { get; }
}

public sealed record CreateEmployee(string? Fullname, string? Mobile)
    : IRequest<Employee>, IEmployeeFields;

public sealed class CreateEmployeeHandler(IEmployeeStore store)
    : IRequestHandler<CreateEmployee, Employee>
{
    public async Task<Employee> Handle(CreateEmployee request, CancellationToken ct)
    {
        // The validation behavior checks both fields before this handler runs.
        var employee = new Employee(request.Fullname!, request.Mobile!);
        store.Add(employee);
        await store.SaveAsync(ct);
        return employee;
    }
}
