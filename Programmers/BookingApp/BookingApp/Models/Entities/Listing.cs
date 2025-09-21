using Microsoft.AspNetCore.Mvc.ViewEngines;

namespace BookingApp.Models.Entities
{
    public class Listing
    {
        public int Id { get; set; }
        public string Title { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;

        public int AddressId { get; set; }
        public Address Address { get; set; }

        public double Latitude { get; set; }
        public double Longitude { get; set; }
        public float Size { get; set; }

        public int GuestsCount { get; set; }
        public decimal PricePerDay { get; set; }
        public bool IsActive { get; set; } = true;
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

        public int RealtorId { get; set; }
        public ApplicationUser Realtor { get; set; } = null!;

        public int StayTypeId { get; set; }
        public StayTypes StayType { get; set; }

        public int PropertyTypeId { get; set; }
        public PropertyTypes PropertyType { get; set; }

        public int CategoryId { get; set; }
        public ListingCategories Category { get; set; }
        public bool AllowsChildren { get; set; }
        public bool ProvidesCribs { get; set; }
        public bool AllowsPets { get; set; }
        public int? BathroomsCount { get; set; }

        public TimeSpan CheckInFrom { get; set; }
        public TimeSpan CheckInTo { get; set; }
        public TimeSpan CheckOutFrom { get; set; }
        public TimeSpan CheckOutTo { get; set; }

        public bool AcceptLongBookings { get; set; }
        public DateTime AvailableFrom { get; set; }
        public string BookingDateOption { get; set; } = "AllYear";


        public ICollection<ListingPhoto> Photos { get; set; } = new List<ListingPhoto>();
        public ICollection<Booking> Bookings { get; set; } = new List<Booking>();
        public ICollection<Review> Reviews { get; set; } = new List<Review>();
        public ICollection<ListingBedrooms> Bedrooms { get; set; } = new List<ListingBedrooms>();
        public ICollection<ListingAvailability> ListingAvailabilities { get; set; } = new List<ListingAvailability>();
        public ICollection<Favorite> FavoritedBy { get; set; } = new List<Favorite>();

        public ICollection<ListingAmenities> ListingAmenities { get; set; } = new List<ListingAmenities>();
    }
}
