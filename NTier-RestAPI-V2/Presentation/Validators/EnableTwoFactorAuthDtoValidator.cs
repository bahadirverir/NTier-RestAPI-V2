using System;
using Entities.DataTransferObjects;
using FluentValidation;

namespace Presentation.Validators
{ 
    public class EnableTwoFactorAuthDtoValidator : AbstractValidator<EnableTwoFactorAuthDto>
    {
        public EnableTwoFactorAuthDtoValidator()
        {
            RuleLevelCascadeMode = CascadeMode.Stop;
            
            RuleFor(x => x.Code)
                .NotEmpty().WithMessage("The 2FA code is required.")
                .Length(6).WithMessage("The 2FA code must be 6 characters long.")
                .Matches("^[0-9]{6}$").WithMessage("The 2FA code must consist of 6 digits.");
        }
    }
}
