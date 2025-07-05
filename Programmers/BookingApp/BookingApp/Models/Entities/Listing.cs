using Microsoft.AspNetCore.Mvc.ViewEngines;

namespace BookingApp.Models.Entities
{
    public class Listing
    {
        public int Id { get; set; }
        public string Title { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;

        public int CityId { get; set; }
        public City City { get; set; }

        public string Address { get; set; } = string.Empty;
        public double Latitude { get; set; }
        public double Longitude { get; set; }

        public int GuestsCount { get; set; }
        public decimal PricePerDay { get; set; }
        public bool IsActive { get; set; } = true;
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

        public int RealtorId { get; set; }
        public ApplicationUser Realtor { get; set; } = null!;
        public int PlacementTypeId { get; set; }
        public PlacementType PlacementType { get; set; } = null!;



        public ICollection<ListingPhoto> Photos { get; set; } = new List<ListingPhoto>();
        public ICollection<Booking> Bookings { get; set; } = new List<Booking>();
        public ICollection<Review> Reviews { get; set; } = new List<Review>();
    }
}
