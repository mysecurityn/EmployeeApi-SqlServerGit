using FluentValidation;
using EmployeeApi.Application.Commands;

namespace EmployeeApi.Application.Validators;

public abstract class EmployeeValidator<T> : AbstractValidator<T> where T : IEmployeeFields
{
    protected EmployeeValidator()
    {
        RuleFor(x => x.Fullname).Cascade(CascadeMode.Stop)
            .NotEmpty().WithMessage("اسم الموظف مطلوب")
            .Must(name => name!.Trim().Length is >= 2 and <= 100)
            .WithMessage("يجب أن يكون طول الاسم بين 2 و100 حرف");

        RuleFor(x => x.Mobile).Cascade(CascadeMode.Stop)
            .NotEmpty().WithMessage("رقم الجوال مطلوب")
            .Must(number => System.Text.RegularExpressions.Regex.IsMatch(
                number!.Trim(), @"\A\+?[0-9]{8,15}\z"))
            .WithMessage("أدخل من 8 إلى 15 رقماً مع علامة + اختيارية في البداية");
    }
}

public sealed class CreateEmployeeValidator : EmployeeValidator<CreateEmployee> { }
public sealed class UpdateEmployeeValidator : EmployeeValidator<UpdateEmployee> { }

