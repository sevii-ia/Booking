using BookingApp.Models.Dtos;

namespace BookingApp.Interfaces
{
    public interface IUserService
    {
        Task SendPasswordResetCodeAsync(string email);
        Task<AuthResultDto> RegisterAsync(RegisterUserDto dto);
        Task<AuthResultDto> LoginAsync(LoginUserDto dto);
        Task<bool> ValidatePasswordResetCodeAsync(string email, string code);
        Task ResetPasswordAsync(ResetPasswordDto dto);
        void SetTokens(HttpResponse response, AuthResultDto tokens, IWebHostEnvironment env);
        Task<AuthResultDto> RegisterHostAsync(RegisterUserDto dto);
    }
}
