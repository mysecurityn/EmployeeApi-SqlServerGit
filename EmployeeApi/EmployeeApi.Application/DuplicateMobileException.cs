namespace EmployeeApi.Application;

public sealed class DuplicateMobileException(Exception innerException)
    : Exception("رقم الجوال مستخدم لموظف آخر.", innerException);
