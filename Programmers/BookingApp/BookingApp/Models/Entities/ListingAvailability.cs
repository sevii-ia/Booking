namespace BookingApp.Models.Entities
{
    public class ListingAvailability
    {
        public int Id { get; set; }
        public int ListingId { get; set; }
        public DateTime AvailableFrom { get; set; }
        public DateTime AvailableTo { get; set; }
        public Listing Listing {  get; set; }
    }
}
