namespace BookingApp.Models.ViewModels
{
    public class CardsViewModel
    {
        public int ListingId { get; set; }
        public string Title { get; set; }
        public string City { get; set; }
        public string Region { get; set; }
        public string Country { get; set; }
        public double Rating { get; set; }
        public string Description { get; set; }
        public List<(string RoomType, int BedsCount)> Bedrooms { get; set; } = new();
        public int ReviewsCount { get; set; }
        public int GuestsCount { get; set; }
        public decimal PricePerDay { get; set; }
        public string? PhotoUrl { get; set; }
    }
}
