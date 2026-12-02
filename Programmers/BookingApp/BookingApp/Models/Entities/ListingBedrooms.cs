namespace BookingApp.Models.Entities
{
    public class ListingBedrooms // Number of rooms and sleeping places.
    {
        public int Id { get; set; } 
        public int BedsCount { get; set; }
        public int ListingId { get; set; }
        public string RoomType { get; set; } = string.Empty;
        public Listing Listing { get; set; }
    }
}
