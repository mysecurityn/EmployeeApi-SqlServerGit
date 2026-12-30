using EmployeeApi.Domain.Entities;

namespace EmployeeApi.Application;

public interface IEmployeeStore
{
    Task<Employee[]> ListAsync(CancellationToken ct);
    Task<Employee?> FindAsync(int id, CancellationToken ct);
    void Add(Employee employee);
    void Remove(Employee employee);
    Task SaveAsync(CancellationToken ct);
}
