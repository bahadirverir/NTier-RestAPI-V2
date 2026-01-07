using Entities.DataTransferObjects;
using FluentValidation;

namespace Presentation.Validators
{
    public class JobDtoForCreateValidator : AbstractValidator<JobDtoForCreate>
    {
        public JobDtoForCreateValidator()
        {
            RuleLevelCascadeMode = CascadeMode.Stop;

            RuleFor(x => x.JobTitle)
                .NotNull().WithMessage("The Field 'JobTitle' is required!!!")
                .MaximumLength(50).WithMessage("The Field 'JobTitle' cannot be longer than 50 characters.")
                .Matches(@"^[a-zA-Z0-9\s]+$").WithMessage("The Field 'JobTitle' must contain only letters and numbers.");

            RuleFor(x => x.DepartmentID)
                .NotNull().WithMessage("The Field 'DepartmentID' is required!!!")
                .GreaterThan(0).WithMessage("The Field 'DepartmentID' must be greater than 0.");
        }
    }
}