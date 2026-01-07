using Entities.DataTransferObjects;
using FluentValidation;

namespace Presentation.Validators
{
    public class UserAuthenticationDtoValidator : AbstractValidator<UserForAuthenticationDto>
    {
        public UserAuthenticationDtoValidator()
        {
            RuleFor(x => x.Email)
                .NotEmpty().WithMessage("Email is required.")
                .EmailAddress().WithMessage("Please enter a valid email address.");

            RuleFor(x => x.Password)
                .NotEmpty().WithMessage("Password is required.");
        }
    }
}
