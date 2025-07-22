namespace BookingApp.Models.Entities
{
    public enum BookingStatus
    {
        Pending,     // очікує підтвердження
        Confirmed,   // підтверджено
        Cancelled    // скасовано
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

    }
}
