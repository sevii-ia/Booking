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
            var subject = "Код підтвердження — Booking";

            var htmlBody = $@"
        <!doctype html>
        <html>
        <head>
        <meta charset='UTF-8'>
        <meta name='viewport' content='width=device-width,initial-scale=1'>
        <style>
            body {{ margin: 0; padding: 0; background: #f4f4f8; font-family: Arial, sans-serif; }}
            .container {{ max-width: 600px; margin: 40px auto; background: #ffffff; border-radius: 8px; overflow: hidden; box-shadow: 0 4px 10px rgba(0,0,0,0.1); }}
            .header {{ background-color: #006cff; color: #fff; padding: 20px; text-align: center; font-size: 22px; font-weight: bold; }}
            .content {{ padding: 30px; color: #333; }}
            .code {{ display: block; background: #eef2ff; color: #006cff; font-size: 28px; font-weight: bold; text-align: center; padding: 20px; margin: 20px auto; width: fit-content; border-radius: 6px; letter-spacing: 4px; }}
            .footer {{ padding: 20px; font-size: 14px; color: #777; text-align: center; background: #f9fafb; }}
        </style>
        </head>
        <body>
        <div class='container'>
            <div class='header'>Booking</div>
            <div class='content'>
            <p>Привіт,</p>
            <p>Ваш код для підтвердження особи:</p>
            <span class='code'>{code}</span>
            <p>Цей код дійсний протягом 10 хвилин. Якщо ви не надсилали цей запит — просто проігноруйте лист.</p>
            </div>
            <div class='footer'>© {DateTime.UtcNow.Year} Booking. Усі права захищені.</div>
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
