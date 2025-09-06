namespace BookingApp.Models.ViewModels
{
    public class ListingViewModel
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
        public string CheckInFrom { get; set; }
        public string CheckInTo { get; set; }
        public string CheckOutFrom { get; set; }
        public string CheckOutTo { get; set; }
        public bool AcceptLongBookings { get; set; }
        public DateTime AvailableFrom { get; set; }
        public string CityName { get; set; }
        public string CountryName { get; set; }
        public string RegionName { get; set; }
        public string AddressStreet { get; set; }
        public string RealtorName { get; set; }
        public List<string> PhotoUrls { get; set; }
        public double? AverageRating { get; set; }
        public List<ReviewViewModel> Reviews { get; set; }
        public string PropertyType { get; set; }
        public string StayType { get; set; }
        public string Category { get; set; }
        public List<string> Amenities { get; set; }
        public List<BedroomViewModel> Bedrooms { get; set; }
        public bool IsFavorite { get; set; }
    }

    public class ReviewViewModel
    {
        public int Id { get; set; }
        public int Rating { get; set; }
        public string Comment { get; set; }
        public string ClientName { get; set; }
        public DateTime CreatedAt { get; set; }
    }

    public class BedroomViewModel
    {
        public string RoomType { get; set; }
        public int BedsCount { get; set; }
    }
}