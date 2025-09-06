using BookingApp.Interfaces;
using BookingApp.Models.Entities;

namespace BookingApp.Services
{
    public class FavoriteService:IFavoriteService
    {
        private readonly IRepository<Favorite> _favoriteRepository;

        public FavoriteService(IRepository<Favorite> favoriteRepository)
        {
            _favoriteRepository = favoriteRepository;
        }

        public async Task<bool> IsFavoriteAsync(int userId, int listingId)
        {
            var list = await _favoriteRepository.GetAsync(
                f => f.UserId == userId && f.ListingId == listingId
            );
            return list.Any();
        }

        public async Task AddToFavoritesAsync(int userId, int listingId)
        {
            var existing = await _favoriteRepository.FindAsync(f => f.UserId == userId && f.ListingId == listingId);
            if (!existing.Any())
            {
                await _favoriteRepository.AddAsync(new Favorite
                {
                    UserId = userId,
                    ListingId = listingId
                });
                await _favoriteRepository.SaveAsync();
            }
        }

        public async Task RemoveFromFavoritesAsync(int userId, int listingId)
        {
            var existing = await _favoriteRepository.FindAsync(f => f.UserId == userId && f.ListingId == listingId);
            if (existing.Any())
            {
                _favoriteRepository.Delete(existing.First());
                await _favoriteRepository.SaveAsync();
            }
        }


        public async Task<List<int>> GetUserFavoritesAsync(int userId)
        {
            var favorites = await _favoriteRepository.GetAsync(f => f.UserId == userId);
            return favorites.Select(f => f.ListingId).ToList();
        }
    }
}
