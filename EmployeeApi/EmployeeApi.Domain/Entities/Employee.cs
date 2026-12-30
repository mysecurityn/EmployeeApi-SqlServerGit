namespace EmployeeApi.Domain.Entities;

public sealed class Employee
{
    public int Id { get; private set; }
    public string Fullname { get; private set; }
    public string Mobile { get; private set; }

    public Employee(string fullname, string mobile)
    {
        Fullname = fullname.Trim();
        Mobile = mobile.Trim();
    }

    public void Update(string fullname, string mobile)
    {
        Fullname = fullname.Trim();
        Mobile = mobile.Trim();
    }
}
