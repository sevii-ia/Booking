using BookingApp.Models.Dtos;
using FluentValidation;

namespace BookingApp.Validators
{
    public class VerifyResetCodeValidator : AbstractValidator<VerifyResetCodeDto>
    {
        public VerifyResetCodeValidator()
        {
            RuleFor(x => x.Email)
                .NotEmpty().WithMessage("Email обов’язковий")
                .EmailAddress().WithMessage("Некоректний email");

            RuleFor(x => x.Code)
                .NotEmpty().WithMessage("Код обов’язковий")
                .Length(4).WithMessage("Код повинен містити 4 символи");
        }
    }

}
