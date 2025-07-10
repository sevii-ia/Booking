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
        // 1. Надіслати код підтвердження на email (для реєстрації чи логіну)
        public async Task SendVerificationCodeAsync(string email)
        {
            // Генеруємо код
            var code = await _emailService.GenerateCodeAsync(email);

            // Формуємо лист
            var subject = "Код підтвердження для Mandroo";
            var body = $"Ваш код підтвердження: <b>{code}</b>. Діє 10 хвилин.";

            await _emailService.SendEmailAsync(new[] { email }, subject, body, isHtml: true);
        }

        // 2. Підтвердити код і зареєструвати користувача
        public async Task<AuthResultDto> RegisterWithCodeAsync(string email, string code)
        {
            // Перевірка коду
            var validCode = await _emailService.ValidateCodeAsync(email, code);
            if (!validCode)
                throw new Exception("Невірний або прострочений код підтвердження.");

            // Перевірка чи існує користувач з таким email
            var existingUser = await _userManager.FindByEmailAsync(email);
            if (existingUser != null)
                throw new Exception("Користувач з таким email вже існує.");

            // Створення нового користувача (без пароля)
            var user = new ApplicationUser
            {
                UserName = email,
                Email = email,
                EmailConfirmed = true // оскільки підтвердили кодом
            };

            var result = await _userManager.CreateAsync(user);
            if (!result.Succeeded)
                throw new Exception(string.Join("; ", result.Errors.Select(e => e.Description)));

            // Створюємо токени
            return await _authService.GenerateAuthTokensAsync(user);
        }

        // 3. Логін за email + кодом
        public async Task<AuthResultDto> LoginWithCodeAsync(string email, string code)
        {
            // Перевірка коду
            var validCode = await _emailService.ValidateCodeAsync(email, code);
            if (!validCode)
                throw new Exception("Невірний або прострочений код підтвердження.");

            var user = await _userManager.FindByEmailAsync(email);
            if (user == null)
                throw new Exception("Користувача з таким email не знайдено.");

            if (!user.EmailConfirmed)
                throw new Exception("Email користувача не підтверджено.");

            // Створюємо токени
            return await _authService.GenerateAuthTokensAsync(user);
        }
    }
}   
