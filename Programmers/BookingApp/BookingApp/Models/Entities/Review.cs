namespace BookingApp.Models.Entities
{
    public class Review
    {
        public int Id { get; set; }
        public int Rating { get; set; }
        public string Comment { get; set; } = string.Empty;
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

        public int ListingId { get; set; }
        public Listing Listing { get; set; } = null!;

        public int ClientId { get; set; }
        public ApplicationUser Client { get; set; } = null!;
    }
}