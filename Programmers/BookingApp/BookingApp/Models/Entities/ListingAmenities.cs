namespace BookingApp.Models.Entities
{
    public class ListingAmenities
    {
        public int Id { get; set; }
        public int ListingId { get; set; }
        public int AmenitiesId { get; set; }
        public Listing Listing { get; set; }
        public Amenities Amenities { get; set; }
    }
}
