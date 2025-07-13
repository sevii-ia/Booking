using BookingApp.Interfaces;
using BookingApp.Models.Entities;
using System.Security.Cryptography;
using BookingApp.Settings;
using Microsoft.Extensions.Caching.Memory;
using Microsoft.Extensions.Options;
using System.Net;
using System.Net.Mail;
using System.Text;

namespace BookingApp.Services
{
    public class EmailService : IEmailService, IDisposable
    {
        private readonly SmtpClient _smtpClient;
        private readonly string _fromAddress;
        private readonly IMemoryCache _memoryCache;

        public EmailService(IMemoryCache memoryCache, IOptions<SmtpSettings> settings)
        {
            _memoryCache = memoryCache;
            _smtpClient = new SmtpClient(settings.Value.SmtpServer, settings.Value.Port);
            _smtpClient.Credentials = new NetworkCredential(settings.Value.Username, settings.Value.Password);
            _smtpClient.EnableSsl = true; // Enable SSL for secure connection
            _fromAddress = settings.Value.Username; // Assuming the username is the email address
        }
        public async Task SendEmailAsync(string[] to, string subject, string body, bool isHtml = false)
        {
            var message = new MailMessage();
            message.From = new MailAddress(_fromAddress);
            foreach (var mail in to)
            {
                message.To.Add(mail);
            }
            message.Subject = subject;
            message.Body = body;
            message.IsBodyHtml = isHtml;
            await SendEmailAsync(message);
        }

        public async Task SendEmailAsync(MailMessage message)
        {
            await _smtpClient.SendMailAsync(message);
        }



        public void Dispose()
        {
            _smtpClient?.Dispose();
        }

        public async Task<string> GenerateCodeAsync(string email)
        {
            const string chars = "ABCDEFGHIJKLMNOPQRSTUVWXYZ0123456789";
            var random = new Random();
            var code = new string(Enumerable.Repeat(chars, 4)
                .Select(s => s[random.Next(s.Length)]).ToArray());

            // Зберігаємо код у пам’яті на 10 хвилин
            var hash = HashCode(code);
            _memoryCache.Set(GetCacheKey(email), hash, TimeSpan.FromMinutes(10));
            return code;
        }
        private string GetCacheKey(string email) => $"email_verif:{email}";

        private string HashCode(string code)
        {
            using var sha256 = SHA256.Create();
            var bytes = Encoding.UTF8.GetBytes(code);
            var hash = sha256.ComputeHash(bytes);
            return Convert.ToBase64String(hash);
        }

        public Task<bool> ValidateCodeAsync(string email, string code)
        {
            var hash = HashCode(code);
            if (_memoryCache.TryGetValue<string>(GetCacheKey(email), out var storedHash) && storedHash == hash)
            {
                _memoryCache.Remove(GetCacheKey(email));
                return Task.FromResult(true);
            }

            return Task.FromResult(false);
        }
    }
}
