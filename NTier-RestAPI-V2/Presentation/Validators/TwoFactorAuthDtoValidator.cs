using Entities.DataTransferObjects;
using FluentValidation;
namespace Presentation.Validators
{ 
    public class TwoFactorAuthDtoValidator : AbstractValidator<TwoFactorAuthDto>
    {
        public TwoFactorAuthDtoValidator()
        {
            RuleFor(x => x.Email)
                .NotEmpty().WithMessage("Email is required.")
                .EmailAddress().WithMessage("Please enter a valid email address.");

            RuleFor(x => x.Token)
                .NotEmpty().WithMessage("Token is required.")
                .Length(6).WithMessage("Token must be 6 characters long.");            
        }
    }
}
