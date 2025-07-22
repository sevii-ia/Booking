using BookingApp.Models.Entities;
using BookingApp.Models.ViewModels;
using FluentValidation;

namespace BookingApp.Validators
{
    public class VerifyCodeValidator : AbstractValidator<VerifyCodeViewModel>
    {
        public VerifyCodeValidator()
        {
            RuleFor(x => x.Email).NotEmpty().EmailAddress();
            RuleFor(x => x.Code).NotEmpty().Length(6);
        }
    }
}
