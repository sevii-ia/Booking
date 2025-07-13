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
        private readonly IEmailService _emailService;
        private readonly IAuthService _authService;

        public UserService(
            UserManager<ApplicationUser> userManager,
            IEmailService emailService,
            IAuthService authService)
        {
            _userManager = userManager;
            _emailService = emailService;
            _authService = authService;
        }
        public async Task<AuthResultDto> RegisterAsync(RegisterUserDto dto)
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

            return await _authService.GenerateAuthTokensAsync(user);
        }
        public async Task<AuthResultDto> LoginAsync(LoginUserDto dto)
        {
            var user = await _userManager.FindByEmailAsync(dto.Email);
            if (user == null)
                throw new Exception("Неправильна пошта або пароль.");

            var validPassword = await _userManager.CheckPasswordAsync(user, dto.Password);
            if (!validPassword)
                throw new Exception("Неправильна пошта або пароль.");

            return await _authService.GenerateAuthTokensAsync(user);
        }


        public async Task SendVerificationCodeAsync(string email)
        {
            var code = await _emailService.GenerateCodeAsync(email);

            var subject = "Код підтвердження для Mandroo";
            var body = $"Ваш код підтвердження: <b>{code}</b>. Діє 10 хвилин.";

            await _emailService.SendEmailAsync(new[] { email }, subject, body, isHtml: true);
        }

        
    }
}   
