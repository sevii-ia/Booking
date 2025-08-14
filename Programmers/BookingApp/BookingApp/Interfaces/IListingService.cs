using BookingApp.Models.Dtos;

namespace BookingApp.Interfaces
{
    public interface IListingService
    {
        Task<int> CreateListingAsync(ListingCreationDto dto, string userId);
    }
}
