using Microsoft.Data.SqlClient;
using EmployeeApi.Application;
using EmployeeApi.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace EmployeeApi.Infrastructure;

public sealed class AppDbContext(DbContextOptions<AppDbContext> options)
    : DbContext(options), IEmployeeStore
{
    public DbSet<Employee> Employees => Set<Employee>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        var employee = modelBuilder.Entity<Employee>();
        employee.ToTable("Employees", "dbo");
        employee.HasKey(x => x.Id).HasName("PK_Employees");
        employee.Property(x => x.Id).UseIdentityColumn(1, 1);
        employee.HasIndex(x => x.Mobile).IsUnique().HasDatabaseName("IX_Employees_Mobile");
        employee.Property(x => x.Fullname).HasColumnName("FullName").HasMaxLength(100).IsRequired();
        employee.Property(x => x.Mobile).HasMaxLength(16).IsRequired();
    }

    public Task<Employee[]> ListAsync(CancellationToken ct)
        => Employees.AsNoTracking().OrderBy(e => e.Id).ToArrayAsync(ct);

    public Task<Employee?> FindAsync(int id, CancellationToken ct)
        => Employees.SingleOrDefaultAsync(e => e.Id == id, ct);

    void IEmployeeStore.Add(Employee employee) => Employees.Add(employee);
    void IEmployeeStore.Remove(Employee employee) => Employees.Remove(employee);
    public async Task SaveAsync(CancellationToken ct)
    {
        try
        {
            await SaveChangesAsync(ct);
        }
        catch (DbUpdateException ex) when (
            ex.InnerException is SqlException { Number: 2601 or 2627 } sql &&
            sql.Message.Contains("IX_Employees_Mobile", StringComparison.OrdinalIgnoreCase))
        {
            throw new DuplicateMobileException(ex);
        }
    }
}
