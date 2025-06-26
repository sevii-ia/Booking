using Microsoft.AspNetCore.Mvc.ViewEngines;

namespace BookingApp.Entities
{
    public class Listing
    {
        public int Id { get; set; }
        public string Title { get; set; }
        public string Description { get; set; }
        public string City { get; set; }
        public string Address { get; set; }
        public double Latitude { get; set; }
        public double Longitude { get; set; }
        public int GuestsCount { get; set; }
        public decimal PricePerNight { get; set; }
        public bool IsActive { get; set; } = true;
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

        public int RealtorId { get; set; }
        public ApplicationUser Realtor { get; set; }

        public ICollection<ListingPhoto> Photos { get; set; }
        public ICollection<Booking> Bookings { get; set; }
        public ICollection<Review> Reviews { get; set; }
    }
}
