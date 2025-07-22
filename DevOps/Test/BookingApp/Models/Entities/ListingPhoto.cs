namespace BookingApp.Models.Entities
{
    public class ListingPhoto
    {
        public int Id { get; set; }
        public string Url { get; set; } = string.Empty;

        public int ListingId { get; set; }
        public Listing Listing { get; set; } = null!;
    }
}
