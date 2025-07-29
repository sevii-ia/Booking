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
        public async Task<AuthResultDto> RegisterHostAsync(RegisterUserDto dto)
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

            await _userManager.AddToRoleAsync(user, "Host");

            return await _authService.GenerateAuthTokensAsync(user);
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

            await _userManager.AddToRoleAsync(user, "User");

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

        public void SetTokens(HttpResponse response, AuthResultDto tokens, IWebHostEnvironment env)
        {
            var secure = !env.IsDevelopment();

            response.Cookies.Append("access_token", tokens.AccessToken, new CookieOptions
            {
                HttpOnly = true,
                Secure = secure,
                SameSite = secure ? SameSiteMode.None : SameSiteMode.Lax,
                Expires = tokens.ExpiresAt,
                Path = "/"
            });

            response.Cookies.Append("refresh_token", tokens.RefreshToken, new CookieOptions
            {
                HttpOnly = true,
                Secure = secure,
                SameSite = secure ? SameSiteMode.None : SameSiteMode.Lax,
                Expires = DateTime.UtcNow.AddDays(7),
                Path = "/"
            });
        }




    }
}   
