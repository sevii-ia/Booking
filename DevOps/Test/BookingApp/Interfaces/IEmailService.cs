using System.Net.Mail;

namespace BookingApp.Interfaces
{
    public interface IEmailService
    {
        Task<string> GenerateCodeAsync(string email);
        Task<bool> ValidateCodeAsync(string email, string code);
        Task SendEmailAsync(string[] to, string subject, string body, bool isHtml = false);
        Task SendEmailAsync(MailMessage message);
    }
}
