using BookingApp.Models.Dtos;

namespace BookingApp.Interfaces
{
    public interface IUserService
    {
        Task RegisterHostAsync(RegisterHostDto dto);
        Task RegisterAsync(RegisterUserDto dto);
        Task LoginAsync(LoginUserDto dto);
        Task LogoutAsync();
        Task SendPasswordResetCodeAsync(string email);
        Task<bool> ValidatePasswordResetCodeAsync(string email, string code);
        Task ResetPasswordAsync(ResetPasswordDto dto);
        Task SendVerificationCodeAsync(string email);
        Task UpdateHostProfileAsync(int userId, UpdateUserProfileDto dto);

    }
}
