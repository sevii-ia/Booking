namespace BookingApp.Models.Dtos
{
    public class ListingDetailsDto
    {
        public int Id { get; set; }
        public string Title { get; set; }
        public string Description { get; set; }
        public decimal PricePerDay { get; set; }
        public int GuestsCount { get; set; }
        public bool AllowsChildren { get; set; }
        public bool ProvidesCribs { get; set; }
        public bool AllowsPets { get; set; }
        public int BathroomsCount { get; set; }
        public float Size { get; set; }
        public TimeSpan? CheckInFrom { get; set; }
        public TimeSpan? CheckInTo { get; set; }
        public TimeSpan? CheckOutFrom { get; set; }
        public TimeSpan? CheckOutTo { get; set; }
        public bool AcceptLongBookings { get; set; }
        public DateTime AvailableFrom { get; set; }
        public string CityName { get; set; }
        public string CountryName { get; set; }
        public string RegionName { get; set; }
        public string AddressStreet { get; set; }
        public string RealtorName { get; set; }
        public List<string> PhotoUrls { get; set; }
        public double? AverageRating { get; set; }
        public List<ReviewDto> Reviews { get; set; }
        public string PropertyType { get; set; }
        public string StayType { get; set; }
        public string Category { get; set; }
        public List<string> Amenities { get; set; }
        public List<BedroomDto> Bedrooms { get; set; }
    }

    public class ReviewDto
    {
        public int Id { get; set; }
        public int Rating { get; set; }
        public string Comment { get; set; }
        public string ClientName { get; set; }
        public DateTime CreatedAt { get; set; }
    }

    public class BedroomDto
    {
        public string RoomType { get; set; }
        public int BedsCount { get; set; }
    }

    public class SearchAvailabilityDto
    {
        public DateTime CheckIn { get; set; }
        public DateTime CheckOut { get; set; }
        public int Guests { get; set; }
    }

}