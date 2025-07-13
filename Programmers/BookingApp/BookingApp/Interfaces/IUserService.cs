using BookingApp.Models.Dtos;

namespace BookingApp.Interfaces
{
    public interface IUserService
    {
        Task SendVerificationCodeAsync(string email);
        Task<AuthResultDto> RegisterAsync(RegisterUserDto dto);
        Task<AuthResultDto> LoginAsync(LoginUserDto dto);
    }
}
