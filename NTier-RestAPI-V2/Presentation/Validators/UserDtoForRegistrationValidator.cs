using Entities.DataTransferObjects;
using FluentValidation;

namespace Presentation.Validators
{ 
    public class UserDtoForRegistrationValidator : AbstractValidator<UserForRegistrationDto>
    {
        public UserDtoForRegistrationValidator()
        {   
            RuleFor(x => x.FirstName)
                .NotEmpty().WithMessage("The Field 'FirstName' is required.")
                .MaximumLength(50).WithMessage("FirstName can be at most 50 characters long.");

            RuleFor(x => x.LastName)
                .NotEmpty().WithMessage("The Field 'LastName' is required.")
                .MaximumLength(50).WithMessage("LastName can be at most 50 characters long.");
            
            RuleFor(x => x.UserName)
                .NotEmpty().WithMessage("The Field 'UserName' is required.")
                .MaximumLength(50).WithMessage("UserName can be at most 50 characters long.");
            
            RuleFor(x => x.Email)
                .NotEmpty().WithMessage("The Field 'Email' is required.")
                .EmailAddress().WithMessage("Please enter a valid email address.");

            RuleFor(x => x.Password)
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
