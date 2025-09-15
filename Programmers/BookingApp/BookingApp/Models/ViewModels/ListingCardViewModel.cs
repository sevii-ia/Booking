using System;

namespace BookingApp.Models.ViewModels
{
    public class ListingCardViewModel
    {
        public int Id { get; set; }
        public string Title { get; set; } = string.Empty;
        public decimal PricePerDay { get; set; }
        public string City { get; set; } = string.Empty;
        public string Country { get; set; } = string.Empty;
        public string PhotoUrl { get; set; } = string.Empty;
        public double AverageRating { get; set; }
        public int ReviewCount { get; set; }
        public string RatingLabel { get; set; } = string.Empty;

        public bool IsFavorite { get; set; }
    }
}
