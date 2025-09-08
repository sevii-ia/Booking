namespace BookingApp.Models.ViewModels
{
    public class FavoriteButtonViewModel
    {
        public int ListingId { get; set; }
        public bool IsFavorite { get; set; }
        public string ButtonStyle { get; set; } = "";
    }
}
