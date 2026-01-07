using Entities.DataTransferObjects;
using FluentValidation;

namespace Presentation.Validators
{ 
    public class EmployeeDtoForCreateValidator : AbstractValidator<EmployeeDtoForCreate>
    {
        public EmployeeDtoForCreateValidator()
        {
            RuleLevelCascadeMode = CascadeMode.Stop;

            RuleFor(x => x.FirstName)
                .NotEmpty().WithMessage("The Field 'FirstName' is required!!!")
                .MaximumLength(50).WithMessage("The Field 'FirstName' cannot be longer than 50 characters.");

            RuleFor(x => x.LastName)
                .NotEmpty().WithMessage("The Field 'LastName' is required!!!")
                .MaximumLength(50).WithMessage("The Field 'LastName' cannot be longer than 50 characters.");

            RuleFor(x => x.Salary)
                .NotNull().WithMessage("The Field 'Salary' is required!!!")
                .GreaterThanOrEqualTo(0).WithMessage("The Field 'Salary' must be >= 0.")
                .LessThanOrEqualTo(9_999_999.999m).WithMessage("The Field 'Salary' must be <= 9,999,999.999");

            RuleFor(x => x.Email)
                .NotEmpty().WithMessage("The Field 'Email' is required!!!")
                .MaximumLength(50).WithMessage("The Field 'Email' cannot be longer than 50 characters.")
                .EmailAddress().WithMessage("The Field 'Email' must be a valid email address.");

            RuleFor(x => x.DepartmentID)
                .NotNull().WithMessage("The Field 'DepartmentID' is required!!!")
                .GreaterThan(0).WithMessage("The Field 'DepartmentID' must be greater than 0.");

            RuleFor(x => x.JobID)
                .NotNull().WithMessage("The Field 'JobID' is required!!!")
                .GreaterThan(0).WithMessage("The Field 'JobID' must be greater than 0.");
        }
    }
}