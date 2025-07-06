using FluentValidation;
using BookingApp.Models.Dtos;

namespace BookingApp.Validators;

public class RegisterUserDtoValidator : AbstractValidator<RegisterUserDto>
{
	public RegisterUserDtoValidator()
	{
		RuleFor(x => x.Email)
			.NotEmpty().WithMessage("Email обов’язковий")
			.EmailAddress().WithMessage("Некоректний email");

		//RuleFor(x => x.Password)
		//	.NotEmpty().WithMessage("Пароль обов’язковий")
		//	.MinimumLength(6).WithMessage("Мінімум 6 символів");

		//RuleFor(x => x.ConfirmPassword)
		//	.Equal(x => x.Password).WithMessage("Паролі не співпадають");

		//RuleFor(x => x.FirstName)
		//	.NotEmpty().WithMessage("Імʼя обов’язкове");

		//RuleFor(x => x.LastName)
		//	.NotEmpty().WithMessage("Прізвище обов’язкове");
	}
}