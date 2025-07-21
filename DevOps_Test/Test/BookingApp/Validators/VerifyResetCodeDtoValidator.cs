using BookingApp.Models.Dtos;
using FluentValidation;

namespace BookingApp.Validators
{
    public class VerifyResetCodeDtoValidator : AbstractValidator<VerifyResetCodeDto>
    {
        public VerifyResetCodeDtoValidator()
        {
            RuleFor(x => x.Email)
                .NotEmpty().WithMessage("Email обов’язковий")
                .EmailAddress().WithMessage("Некоректний email");

            RuleFor(x => x.Code)
                .NotEmpty().WithMessage("Код обов’язковий")
                .Length(4).WithMessage("Код має містити 4 символи");
        }
    }
}
