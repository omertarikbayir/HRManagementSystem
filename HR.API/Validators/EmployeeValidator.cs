using FluentValidation;
using HR.Core.Models;

namespace HR.API.Validators
{
    public class EmployeeValidator : AbstractValidator<Employee>
    {
        public EmployeeValidator()
        {
            RuleFor(e => e.FirstName).NotEmpty().MaximumLength(50);
            RuleFor(e => e.LastName).NotEmpty().MaximumLength(50);
            RuleFor(e => e.Email).NotEmpty().EmailAddress();
            RuleFor(e => e.BaseSalary).GreaterThan(0);
        }
    }
}