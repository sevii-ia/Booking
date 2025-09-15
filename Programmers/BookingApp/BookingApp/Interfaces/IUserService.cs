using BookingApp.Models.Dtos;
using BookingApp.Models.Entities;
using BookingApp.Models.ViewModels;
using Microsoft.AspNetCore.Identity;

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
        Task<ApplicationUser> GetUserProfileAsync(int userId);
        Task ChangePasswordAsync(int userId, ChangePasswordDto dto);
        Task<IdentityResult> UpdateUserAsync(int userId, UpdateUserProfileDto dto);

        Task<IEnumerable<BookingDto>> GetUserBookingsAsync(int userId);
        Task<List<CardsViewModel>> GetUserListingsAsync(int userId);
        Task UpdateHostAsync(int userId, UpdateHostDto dto);

        Task UpdateBookingStatusAsync(int bookingId, string newStatus, int userId);

    }
}
