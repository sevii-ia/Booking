namespace BookingApp.Models.Entities
{
    public class ListingBedrooms// кількість кімнат та спальних місць
    {
        public int Id { get; set; } 
        public int BedsCount { get; set; }
        public int ListingId { get; set; }
        public string RoomType { get; set; } = string.Empty;
        public Listing Listing { get; set; }
    }
}
