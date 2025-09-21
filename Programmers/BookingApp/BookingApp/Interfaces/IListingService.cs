using BookingApp.Models.Dtos;
using BookingApp.Models.Entities;
using BookingApp.Models.ViewModels;
using BookingApp.Models.Queries;

namespace BookingApp.Interfaces
{
    public interface IListingService
    {
        Task<int> CreateListingAsync(ListingCreationDto dto, string userId);
        Task<List<StayTypes>> GetStayTypesAsync();
        Task<List<PropertyTypes>> GetPropertyTypesAsync();
        Task<List<ListingCategories>> GetListingCategoriesAsync();
        Task<Country> GetOrCreateCountryAsync(string countryName);
        Task<Region> GetOrCreateRegionAsync(string regionName, int countryId);
        Task<City> GetOrCreateCityAsync(string cityName, int regionId, double lat, double lon);
        Task<Address> GetOrCreateAddressAsync(string street, string zip, string apartment, int cityId, double lat, double lon);
        Task<ListingDetailsDto> GetListingDetailsAsync(int listingId);
        Task<List<Amenities>> GetAmenitiesAsync();
        Task<Listing?> GetListingByIdForHostAsync(int listingId, int hostId);
        Task UpdateListingAsync(Listing listing);
        Task DeleteListingAsync(int id);
        Task<ListingBookingViewModel?> GetListingForBookingAsync(int listingId);

        Task<List<Listing>> SearchListingsAsync(ListingSearchQuery query);
        Task<decimal> GetMinPriceAsync();
        Task<decimal> GetMaxPriceAsync();
        Task<List<string>> GetAllCitiesAsync();
        Task<List<int>> GetBedroomCountsAsync();
        Task<List<int>> GetBathroomCountsAsync();
    }
}
