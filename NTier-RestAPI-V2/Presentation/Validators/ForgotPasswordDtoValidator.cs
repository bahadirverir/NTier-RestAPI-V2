using Entities.DataTransferObjects;
using FluentValidation;

namespace Presentation.Validators
{ 
    public class ForgotPasswordDtoValidator : AbstractValidator<ForgotPasswordDto>
    {
        public ForgotPasswordDtoValidator()
        {
            RuleFor(x => x.Email)
                .NotEmpty().WithMessage("Email is required.")
                .EmailAddress().WithMessage("Email is not valid.");
            
            RuleFor(x => x.ClientUri)
                .NotEmpty().WithMessage("ClientUri is required.");
        }
    }
}
