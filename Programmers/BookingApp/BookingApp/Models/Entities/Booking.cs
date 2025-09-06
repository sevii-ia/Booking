namespace BookingApp.Models.Entities
{
    public enum BookingStatus
    {
        Pending,
        Confirmed,
        Cancelled
    }

    public class Booking
    {
        public int Id { get; set; }

        public DateTime CheckInDate { get; set; }
        public DateTime CheckOutDate { get; set; }

        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
        public BookingStatus Status { get; set; } = BookingStatus.Pending;

        public int ListingId { get; set; }
        public Listing Listing { get; set; } = null!;

        public int ClientId { get; set; }
        public ApplicationUser Client { get; set; } = null!;

        public string Email { get; set; } = string.Empty;
        public string FirstName { get; set; } = string.Empty;
        public string LastName { get; set; } = string.Empty;
        public string PhoneNumber { get; set; } = string.Empty;
        public string Country { get; set; } = string.Empty;

        public bool IsForMyself { get; set; }
        public bool IsBusinessTrip { get; set; }
        public string? BedPreference { get; set; }
        public string? SpecialRequests { get; set; }
        public string? ArrivalTime { get; set; }
    }
}
