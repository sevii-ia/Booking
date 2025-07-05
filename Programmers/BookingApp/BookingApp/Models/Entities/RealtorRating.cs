namespace BookingApp.Models.Entities
{
    public class RealtorRating
    {
        public int Id { get; set; }
        public int Rating { get; set; }
        public string Comment { get; set; } = string.Empty;
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

        public int RealtorId { get; set; }
        public ApplicationUser Realtor { get; set; } = null!;

        public int ClientId { get; set; }
        public ApplicationUser Client { get; set; } = null!;

    }
}
