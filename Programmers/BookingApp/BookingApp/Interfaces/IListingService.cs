using BookingApp.Models.Dtos;
using BookingApp.Models.Entities;

namespace BookingApp.Interfaces
{
    public interface IListingService
    {
        Task<int> CreateListingAsync(ListingCreationDto dto, string userId);
        Task<List<StayTypes>> GetStayTypesAsync();
    }
}
