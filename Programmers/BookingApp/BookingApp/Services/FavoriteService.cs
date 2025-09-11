using BookingApp.Interfaces;
using BookingApp.Models.Entities;
using BookingApp.Models.ViewModels;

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
        public async Task<List<CardsViewModel>> GetUserFavoritesCardsAsync(int userId)
        {
            var favorites = await _favoriteRepository.GetAsync(
                filter: f => f.UserId == userId,
                includeProperties: "Listing.Address.City.Region.Country,Listing.Reviews,Listing.Bedrooms,Listing.Photos"
            );

            return favorites.Select(f => new CardsViewModel
            {
                Id = f.Listing.Id,
                Title = f.Listing.Title,
                City = f.Listing.Address.City.Name,
                Region = f.Listing.Address.City.Region.Name,
                Country = f.Listing.Address.City.Region.Country.Name,
                Description = f.Listing.Description,
                PricePerDay = f.Listing.PricePerDay,
                GuestsCount = f.Listing.GuestsCount,
                ReviewsCount = f.Listing.Reviews.Count,
                Rating = f.Listing.Reviews.Any()
                    ? f.Listing.Reviews.Average(r => r.Rating)
                    : 0,
                Bedrooms = f.Listing.Bedrooms
                    .Select(b => new BedroomCardViewModel
                    {
                        RoomType = b.RoomType,
                        BedsCount = b.BedsCount
                    })
                    .ToList(),

                PhotoUrl = f.Listing.Photos.FirstOrDefault()?.Url,
                ProvidesCribs = f.Listing.ProvidesCribs,
            }).ToList();
        }



        public async Task<List<int>> GetUserFavoritesAsync(int userId)
        {
            var favorites = await _favoriteRepository.GetAsync(f => f.UserId == userId);
            return favorites.Select(f => f.ListingId).ToList();
        }
    }
}
