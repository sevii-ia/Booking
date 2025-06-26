namespace BookingApp.Entities
{
    public class Review
    {
        public int Id { get; set; }
        public int Rating { get; set; }
        public string Comment { get; set; }
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

        public int ListingId { get; set; }
        public Listing Listing { get; set; }

        public int ClientId { get; set; }
        public ApplicationUser Client { get; set; }
    }
}
