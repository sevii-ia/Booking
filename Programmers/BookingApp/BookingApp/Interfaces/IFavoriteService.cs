namespace BookingApp.Interfaces
{
    public interface IFavoriteService
    {
        Task<bool> IsFavoriteAsync(int userId, int listingId);
        Task AddToFavoritesAsync(int userId, int listingId);
        Task RemoveFromFavoritesAsync(int userId, int listingId);
        Task<List<int>> GetUserFavoritesAsync(int userId);
    }
}
