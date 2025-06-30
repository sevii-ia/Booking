using Microsoft.AspNetCore.Identity;

namespace BookingApp.Entities
{
    public class AppUser : IdentityUser<int>
    {
        public ICollection<RefreshToken> RefreshTokens { get; set; }

    }
}
