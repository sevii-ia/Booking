using System.Collections.Generic;

namespace BookingApp.Models.ViewModels
{
    public class HomeIndexViewModel
    {
        public List<ListingCardViewModel> TopCottages { get; set; } = new();
        public List<ListingCardViewModel> PopularListings { get; set; } = new();
    }
}
