using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc.ViewEngines;
using System.Reflection;

namespace BookingApp.Models.Entities
{
    public class ApplicationUser: IdentityUser<int>
    {
        public string FirstName { get; set; } = string.Empty;
        public string LastName { get; set; } = string.Empty;
        public DateTime? Birthday { get; set; } 
        public bool IsBlocked { get; set; } = false;
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
        public string? UserPhotoUrl { get; set; }
        public string? Citizenship { get; set; }
        public string? Sex { get; set; }
        public string? OwnerType { get; set; }

        public ICollection<Listing> Listings { get; set; } = new List<Listing>();
        public ICollection<Booking> Bookings { get; set; } = new List<Booking>();
        public ICollection<Review> Reviews { get; set; } = new List<Review>();
        public ICollection<RealtorRating> RealtorRatingsGiven { get; set; } = new List<RealtorRating>();
        public ICollection<RealtorRating> RealtorRatingsReceived { get; set; } = new List<RealtorRating>();
        public ICollection<AdminLog> AdminLogs { get; set; } = new List<AdminLog>();
        //public ICollection<RefreshToken> RefreshTokens { get; set; } = new List<RefreshToken>();
        public ICollection<Favorite> Favorites { get; set; } = new List<Favorite>();
        public bool IsSubscribedToNewsletter { get; set; } = false;

    }
}
