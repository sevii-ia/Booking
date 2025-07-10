using BookingApp.Models.Dtos;

namespace BookingApp.Interfaces
{
    public interface IUserService
    {
        Task SendVerificationCodeAsync(string email);
        Task<AuthResultDto> RegisterWithCodeAsync(string email, string code);
        Task<AuthResultDto> LoginWithCodeAsync(string email, string code);
    }
}
