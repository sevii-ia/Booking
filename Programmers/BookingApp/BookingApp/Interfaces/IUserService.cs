using BookingApp.Models.Dtos;

namespace BookingApp.Interfaces
{
    public interface IUserService
    {
        Task SendCodeToEmailAsync(string email);
        Task<AuthResultDto> VerifyCodeAndRegisterAsync(string email, string code);
    }
}
