using Entities.DataTransferObjects;
using FluentValidation;

namespace Presentation.Validators
{ 
    public class RefreshTokenRequestDtoValidator : AbstractValidator<RefreshTokenRequestDto>
    {
        public RefreshTokenRequestDtoValidator()
        {
            RuleFor(x => x.AccessToken)
                .NotEmpty().WithMessage("The Field 'AccessToken' is required.");

            RuleFor(x => x.RefreshToken)
                .NotEmpty().WithMessage("The Field 'RefreshToken' is required.");
        }
    }
}
