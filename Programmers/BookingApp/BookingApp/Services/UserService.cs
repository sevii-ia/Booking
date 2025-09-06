using BookingApp.Interfaces;
using BookingApp.Models.Dtos;
using BookingApp.Models.Entities;
using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.Caching.Memory;

namespace BookingApp.Services
{
    public class UserService : IUserService
    {
        private readonly UserManager<ApplicationUser> _userManager;
        private readonly SignInManager<ApplicationUser> _signInManager;
        private readonly IEmailService _emailService;

        public UserService(
            UserManager<ApplicationUser> userManager,
            SignInManager<ApplicationUser> signInManager,
            IEmailService emailService)
        {
            _userManager = userManager;
            _signInManager = signInManager;
            _emailService = emailService;
        }
        public async Task UpdateHostProfileAsync(int userId, UpdateUserProfileDto dto)
        {
            var user = await _userManager.FindByIdAsync(userId.ToString());
            if (user == null)
                throw new Exception("Користувача не знайдено");

            user.FirstName = dto.FirstName;
            user.LastName = dto.LastName;
            user.Sex = dto.Sex;
            user.Birthday = dto.Birthday;
            user.Email = dto.Email;            // ⚠ if email is used for login, be careful (identity lockout rules apply)
            user.Citizenship = dto.Citizenship;
            user.OwnerType = dto.OwnerType;
            user.PhoneNumber = dto.PhoneNumber;

            var result = await _userManager.UpdateAsync(user);
            if (!result.Succeeded)
                throw new Exception(string.Join("; ", result.Errors.Select(e => e.Description)));
        }


        public async Task RegisterHostAsync(RegisterHostDto dto)
        {
            if ((await _userManager.FindByEmailAsync(dto.Email)) != null)
                throw new Exception("Користувач з таким email вже існує.");

            if ((await _userManager.FindByNameAsync(dto.UserName)) != null)
                throw new Exception("Користувач з таким ім'ям вже існує.");

            var user = new ApplicationUser
            {
                UserName = dto.UserName,
                Email = dto.Email,
                EmailConfirmed = false
            };

            var result = await _userManager.CreateAsync(user, dto.Password);
            if (!result.Succeeded)
            {
                throw new Exception(string.Join("; ", result.Errors.Select(e => e.Description)));
            }

            await _userManager.AddToRoleAsync(user, "Host");
            await _signInManager.SignInAsync(user, isPersistent: false);
        }

        public async Task RegisterAsync(RegisterUserDto dto)
        {
            if ((await _userManager.FindByEmailAsync(dto.Email)) != null)
                throw new Exception("Користувач з таким email вже існує.");


            if ((await _userManager.FindByNameAsync(dto.UserName)) != null)
                throw new Exception("Користувач з таким ім'ям вже існує.");

            var user = new ApplicationUser
            {
                UserName = dto.UserName,
                Email = dto.Email,
                EmailConfirmed = true
            };

            var result = await _userManager.CreateAsync(user, dto.Password);
            if (!result.Succeeded)
                throw new Exception(string.Join("; ", result.Errors.Select(e => e.Description)));

            await _userManager.AddToRoleAsync(user, "User");

            await _signInManager.SignInAsync(user, isPersistent: false);
        }
        public async Task LoginAsync(LoginUserDto dto)
        {
            var user = await _userManager.FindByEmailAsync(dto.Email);
            if (user == null)
                throw new Exception("Неправильна пошта або пароль.");
            if (user.LockoutEnd > DateTimeOffset.Now)
                throw new Exception( $"Ваш акаунт заблокований до {user.LockoutEnd.Value.LocalDateTime}", null);

            var result = await _signInManager.PasswordSignInAsync(user, dto.Password, isPersistent: false, lockoutOnFailure: false);
            if (!result.Succeeded)
                throw new Exception("Неправильна пошта або пароль.");
        }
        public async Task LogoutAsync()
        {
            await _signInManager.SignOutAsync();
        }


       public async Task SendPasswordResetCodeAsync(string email)
        {
            var user = await _userManager.FindByEmailAsync(email);
            if (user == null)
                throw new Exception("Користувача з такою поштою не знайдено.");

            var code = await _emailService.GenerateCodeAsync(email);
            var subject = "Код підтвердження — Livo";

            var htmlBody = $@"
            <!doctype html>
            <html>
            <head>
            <meta charset='UTF-8'>
            <meta name='viewport' content='width=device-width,initial-scale=1'>
            <style>
                body {{ margin: 0; padding: 0; background: #f4f4f8; font-family: Arial, sans-serif; }}
                .container {{ max-width: 600px; margin: 40px auto; background: #ffffff; border-radius: 8px; overflow: hidden; box-shadow: 0 4px 10px rgba(0,0,0,0.1); }}
                .header {{ background-color: #46818F; color: #fff; padding: 20px; text-align: center; font-size: 22px; font-weight: bold; }}
                .logo {{ display: block; margin: 0 auto 10px auto; width: 60px; height: auto; }}
                .content {{ padding: 30px; color: #333; }}
                .code {{ display: block; background: #eef2ff; color: #46818F; font-size: 28px; font-weight: bold; text-align: center; padding: 20px; margin: 20px auto; width: fit-content; border-radius: 6px; letter-spacing: 4px; }}
                .footer {{ padding: 20px; font-size: 14px; color: #777; text-align: center; background: #f9fafb; }}
            </style>
            </head>
            <body>
            <div class='container'>
                <div class='header'>
                    <img src='@Url.Content(""~/images/ui/icons/logo.svg"")' alt='Livo Logo' class='logo' />
                    Livo
                </div>
                <div class='content'>
                    <p>Привіт,</p>
                    <p>Ваш код для підтвердження особи:</p>
                    <span class='code'>{{code}}</span>
                    <p>Цей код дійсний протягом 10 хвилин. Якщо ви не надсилали цей запит — просто проігноруйте лист.</p>
                </div>
                <div class='footer'>© {{DateTime.UtcNow.Year}} Livo. Усі права захищені.</div>
            </div>
            </body>
            </html>

        ";

            await _emailService.SendEmailAsync(new[] { email }, subject, htmlBody, isHtml: true);
        }
        public async Task<bool> ValidatePasswordResetCodeAsync(string email, string code)
        {
            return await _emailService.ValidateCodeAsync(email, code);
        }
        public async Task ResetPasswordAsync(ResetPasswordDto dto)
        {
            var user = await _userManager.FindByEmailAsync(dto.Email);
            if (user == null)
                throw new Exception("Користувача не знайдено.");

            var token = await _userManager.GeneratePasswordResetTokenAsync(user);
            var result = await _userManager.ResetPasswordAsync(user, token, dto.Password);

            if (!result.Succeeded)
                throw new Exception(string.Join("; ", result.Errors.Select(e => e.Description)));
        }

        public async Task SendVerificationCodeAsync(string email)
        {
            var code = await _emailService.GenerateCodeAsync(email);
            var subject = "Код підтвердження реєстрації";
            var body = $"Ваш код: <b>{code}</b>. Діє 10 хвилин.";
            await _emailService.SendEmailAsync(new[] { email }, subject, body, isHtml: true);
        }


        public async Task<ApplicationUser> GetUserProfileAsync(int userId)
        {
            var user = await _userManager.FindByIdAsync(userId.ToString());
            if (user == null)
                throw new Exception("Користувача не знайдено");

            return user;
        }

        public async Task ChangePasswordAsync(int userId, ChangePasswordDto dto)
        {
            var user = await _userManager.FindByIdAsync(userId.ToString());
            if (user == null)
                throw new Exception("Користувача не знайдено");

            var result = await _userManager.ChangePasswordAsync(user, dto.CurrentPassword, dto.NewPassword);
            if (!result.Succeeded)
                throw new Exception(string.Join("; ", result.Errors.Select(e => e.Description)));
        }


    }
}
