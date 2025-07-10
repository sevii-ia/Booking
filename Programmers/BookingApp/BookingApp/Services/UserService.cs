using BookingApp.Interfaces;
using BookingApp.Models.Dtos;

namespace BookingApp.Services
{
    public class UserService : IUserService
    {
        public Task SendCodeToEmailAsync(string email)
        {
            throw new NotImplementedException();
        }

        public Task<AuthResultDto> VerifyCodeAndRegisterAsync(string email, string code)
        {
            throw new NotImplementedException();
        }
    }
}
