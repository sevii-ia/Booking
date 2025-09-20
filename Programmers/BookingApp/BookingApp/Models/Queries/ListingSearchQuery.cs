using System.Collections.Generic;

namespace BookingApp.Models.Queries
{
    public class ListingSearchQuery
    {
        public string? City { get; set; }
        public decimal? MinPrice { get; set; }
        public DateTime? CheckInDate { get; set; }
        public DateTime? CheckOutDate { get; set; }
        public int? Adults { get; set; }
        public decimal? MaxPrice { get; set; }
        public List<string>? Types { get; set; }
        public List<string>? Amenities { get; set; }
        public int? MinRating { get; set; }
        public List<string>? Categories { get; set; }
        public int? Bedrooms { get; set; }
        public int? Bathrooms { get; set; }

        public int Page { get; set; } = 1;
        public int PageSize { get; set; } = 20;
        public string? SortBy { get; set; }
    }
}