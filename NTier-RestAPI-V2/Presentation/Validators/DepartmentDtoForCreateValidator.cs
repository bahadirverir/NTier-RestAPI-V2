using Entities.DataTransferObjects;
using FluentValidation;

namespace Presentation.Validators
{ 
    public class DepartmentDtoForCreateValidator : AbstractValidator<DepartmentDtoForCreate>
    {
        public DepartmentDtoForCreateValidator()
        {
            RuleLevelCascadeMode = CascadeMode.Stop;

            RuleFor(x => x.DepartmentName)
                .NotEmpty().WithMessage("The Field 'DepartmentName' name is required.")
                .MaximumLength(50).WithMessage("The Field 'DepartmentName' cannot be longer than 50 characters.")
                .Matches(@"^[a-zA-Z0-9\s]+$").WithMessage("The Field 'DepartmentName' must contain only letters and numbers.");

            RuleFor(x => x.EmailAddress)
                .NotEmpty().WithMessage("The Field 'EmailAddress' is required.")
                .MaximumLength(50).WithMessage("The Field 'EmailAddress' cannot be longer than 50 characters.")
                .EmailAddress().WithMessage("The Field 'EmailAddress' must be a valid email address.");

            RuleFor(x => x.PhoneNumber)
                .NotEmpty().WithMessage("The Field 'PhoneNumber' is required.")
                .MaximumLength(20).WithMessage("The Field 'PhoneNumber' cannot be longer than 20 characters.")
                .Matches(@"^\+?[0-9\s\-]+$").WithMessage("The Field 'PhoneNumber' must be a valid phone number.");
        }
    }
}