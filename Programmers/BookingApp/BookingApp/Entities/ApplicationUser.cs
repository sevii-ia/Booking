using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc.ViewEngines;
using System.Reflection;

namespace BookingApp.Entities
{
    public class ApplicationUser: IdentityUser<int>
    {
        public int Id { get; set; }
        public string FullName { get; set; } = string.Empty;
        public string Role { get; set; } = string.Empty;
        public bool IsBlocked { get; set; } = false;
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

        public ICollection<Listing> Listings { get; set; } = new List<Listing>();
        public ICollection<Booking> Bookings { get; set; } = new List<Booking>();
        public ICollection<Review> Reviews { get; set; } = new List<Review>();
        public ICollection<RealtorRating> RealtorRatingsGiven { get; set; } = new List<RealtorRating>();
        public ICollection<RealtorRating> RealtorRatingsReceived { get; set; } = new List<RealtorRating>();
        public ICollection<AdminLog> AdminLogs { get; set; } = new List<AdminLog>();
        public ICollection<RefreshToken> RefreshTokens { get; set; } = new List<RefreshToken>();

    }
}
