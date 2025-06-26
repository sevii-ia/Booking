namespace BookingApp.Entities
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
        public DateTime StartDate { get; set; }
        public DateTime EndDate { get; set; }
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
        public BookingStatus Status { get; set; } = BookingStatus.Pending;

        public int ListingId { get; set; }
        public Listing Listing { get; set; }

        public int ClientId { get; set; }
        public ApplicationUser Client { get; set; }
    }
}
