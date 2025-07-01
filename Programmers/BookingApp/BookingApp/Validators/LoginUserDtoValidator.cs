using FluentValidation;
using BookingApp.DTOs;

namespace BookingApp.Validators;

public class LoginUserDtoValidator : AbstractValidator<LoginUserDto>
{
	public LoginUserDtoValidator()
	{
		RuleFor(x => x.Email)
			.NotEmpty().WithMessage("Email обов’язковий")
			.EmailAddress().WithMessage("Некоректний формат email");

		RuleFor(x => x.Password)
			.NotEmpty().WithMessage("Пароль обов’язковий");
	}
}