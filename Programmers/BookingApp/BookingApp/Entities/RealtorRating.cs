namespace BookingApp.Entities
{
    public class RealtorRating
    {
        public int Id { get; set; }
        public int Rating { get; set; }
        public string Comment { get; set; }
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

        public int RealtorId { get; set; }
        public ApplicationUser Realtor { get; set; }

        public int ClientId { get; set; }
        public ApplicationUser Client { get; set; }
    }
}
