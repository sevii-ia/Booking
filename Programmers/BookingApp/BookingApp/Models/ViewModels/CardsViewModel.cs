namespace BookingApp.Models.ViewModels
{
    public class CardsViewModel
    {
        public int Id { get; set; }
        public string Title { get; set; }
        public string City { get; set; }
        public string Region { get; set; }
        public string Country { get; set; }
        public double Rating { get; set; }
        public string Description { get; set; }
        public List<BedroomCardViewModel> Bedrooms { get; set; } = new();

        public int ReviewsCount { get; set; }
        public int GuestsCount { get; set; }
        public decimal PricePerDay { get; set; }
        public string? PhotoUrl { get; set; }
        public bool IsFavorite { get; set; }
        public bool ProvidesCribs { get; set; }
    }
    public class BedroomCardViewModel
    {
        public string RoomType { get; set; } = null!;
        public int BedsCount { get; set; }
    }

}
