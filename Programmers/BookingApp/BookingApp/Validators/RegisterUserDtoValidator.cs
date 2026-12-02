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
            //	.NotEmpty().WithMessage("Password is required")
            //	.MinimumLength(6).WithMessage("At least 6 characters");

		//RuleFor(x => x.ConfirmPassword)
            //	.Equal(x => x.Password).WithMessage("Passwords do not match");

		//RuleFor(x => x.FirstName)
            //	.NotEmpty().WithMessage("First name is required");

		//RuleFor(x => x.LastName)
            //	.NotEmpty().WithMessage("Last name is required");
	}
}
