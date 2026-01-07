using System;
using Entities.DataTransferObjects;
using FluentValidation;

namespace Presentation.Validators
{ 
    public class ChangePasswordDtoValidator : AbstractValidator<ChangePasswordDto>
    {
        public ChangePasswordDtoValidator()
        {
            RuleFor(x => x.CurrentPassword)
                .NotEmpty().WithMessage("Current password is required.");
            
            RuleFor(x => x.NewPassword)
                .NotEmpty().WithMessage("The Field 'Password' is required.")
                .MinimumLength(8).WithMessage("Passwords must be at least 8 characters.")
                .Matches("[^a-zA-Z0-9]").WithMessage("Passwords must have at least one non alphanumeric character.")
                .Matches("[0-9]").WithMessage("Passwords must have at least one digit ('0'-'9').")
                .Matches("[A-Z]").WithMessage("Passwords must have at least one uppercase ('A'-'Z').")
                .Matches("[a-z]").WithMessage("Passwords must have at least one lowercase ('a'-'z').")
                .Must(p =>
                {
                    if (string.IsNullOrEmpty(p))
                        return false;

                    var distinctChars = p.Distinct().Count();
                    return distinctChars >= 3;
                })
                .WithMessage("Passwords must use at least 3 different characters.");
        }
    }
}