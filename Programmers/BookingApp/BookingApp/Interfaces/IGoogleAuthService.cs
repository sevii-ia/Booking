using BookingApp.Models.Dtos;
using BookingApp.Models.Entities;

namespace BookingApp.Interfaces
{
    public interface IGoogleAuthService
    {
        Task<ApplicationUser> ExternalLoginUserAsync(string code);
    }
}
