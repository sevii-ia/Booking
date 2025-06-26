using Microsoft.AspNetCore.Mvc.ViewEngines;
using System.Reflection;

namespace BookingApp.Entities
{
    public class ApplicationUser//: IdentityUser<int>
    {
        public string FullName { get; set; }

        public string Role { get; set; } 
        public bool IsBlocked { get; set; } = false;
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

        public ICollection<Listing> Listings { get; set; }
        public ICollection<Booking> Bookings { get; set; }
        public ICollection<Review> Reviews { get; set; }
        public ICollection<RealtorRating> RealtorRatingsGiven { get; set; }
        public ICollection<RealtorRating> RealtorRatingsReceived { get; set; }
        public ICollection<AdminLog> AdminLogs { get; set; }
        public ICollection<RefreshToken> RefreshTokens { get; set; }
    }
}
