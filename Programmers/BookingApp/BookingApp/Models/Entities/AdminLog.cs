namespace BookingApp.Models.Entities
{
    public class AdminLog
    {
        public int Id { get; set; }
        public string Action { get; set; } = string.Empty;
        public int TargetId { get; set; }
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

        public int AdminId { get; set; }
        public ApplicationUser Admin { get; set; } = null!;
    }
}
