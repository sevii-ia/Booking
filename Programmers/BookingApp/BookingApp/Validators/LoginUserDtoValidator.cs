using FluentValidation;
using BookingApp.Models.Dtos;

namespace BookingApp.Validators;

public class LoginUserDtoValidator : AbstractValidator<LoginUserDto>
{
	public LoginUserDtoValidator()
	{
		RuleFor(x => x.Email)
			.NotEmpty().WithMessage("Email обов’язковий")
			.EmailAddress().WithMessage("Некоректний формат email");
	}
}