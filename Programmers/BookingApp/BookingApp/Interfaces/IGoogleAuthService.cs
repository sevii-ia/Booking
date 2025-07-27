using BookingApp.Models.Dtos;

namespace BookingApp.Interfaces
{
    public interface IGoogleAuthService
    {
        Task<AuthResultDto> ExternalLoginAsync(string code);
    }
}
