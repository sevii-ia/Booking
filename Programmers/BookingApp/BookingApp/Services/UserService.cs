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

            user.OwnerType = dto.OwnerType;
            user.LastName = dto.LastName;
            user.Birthday = dto.Birthday;

            var result = await _userManager.UpdateAsync(user);
            if (!result.Succeeded)
                throw new Exception(string.Join("; ", result.Errors.Select(e => e.Description)));
        }

        public async Task RegisterHostAsync(RegisterHostDto dto)
        {
            //var existingUser = await _userManager.FindByEmailAsync(dto.Email);
            //if (existingUser != null)
            //    throw new Exception("Користувач з таким email вже існує.");

            var user = new ApplicationUser
            {
                FirstName = dto.FirstName,
                UserName = dto.FirstName,
                Email = dto.Email,
                EmailConfirmed = false
            };

            var result = await _userManager.CreateAsync(user, dto.Password);
            if (!result.Succeeded)
                Console.WriteLine(string.Join("; ", result.Errors.Select(e => e.Description)));

            await _userManager.AddToRoleAsync(user, "Host");

            await _signInManager.SignInAsync(user, isPersistent: false);
        }

        public async Task RegisterAsync(RegisterUserDto dto)
        {
            var existingUser = await _userManager.FindByEmailAsync(dto.Email);
            if (existingUser != null)
                throw new Exception("Користувач з таким email вже існує.");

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
            var subject = "Код для підтвердження особи";
            var body = $"Ваш код: <b>{code}</b>. Діє 10 хвилин.";

            await _emailService.SendEmailAsync(new[] { email }, subject, body, isHtml: true);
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





    }
}
