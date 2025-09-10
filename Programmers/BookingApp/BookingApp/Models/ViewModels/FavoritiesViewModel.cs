using BookingApp.Models.Entities;

namespace BookingApp.Models.ViewModels
{
    public class FavoritiesViewModel
    {
        public ApplicationUser User { get; set; } = null!;
        public List<CardsViewModel> Favorites { get; set; } = new();
    }
}
