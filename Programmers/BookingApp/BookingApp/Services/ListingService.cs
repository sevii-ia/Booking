using BookingApp.Interfaces;
using BookingApp.Models.Dtos;
using BookingApp.Models.Entities;
using Microsoft.AspNetCore.Identity;

namespace BookingApp.Services
{
    public class ListingService:IListingService
    {
        private readonly IRepository<Listing> _listingRepository;
        private readonly UserManager<ApplicationUser> _userManager;
        private readonly IRepository<StayTypes> _stayTypesRepository;

        public ListingService(IRepository<Listing> listingRepository,
                              UserManager<ApplicationUser> userManager,
                              IRepository<StayTypes> stayTypesRepository)
        {
            _listingRepository = listingRepository;
            _userManager = userManager;
            _stayTypesRepository = stayTypesRepository;
        }
        public async Task<List<StayTypes>> GetStayTypesAsync()
        {
            return await _stayTypesRepository.GetAsync();
        }
        public async Task<int> CreateListingAsync(ListingCreationDto dto, string userId)
        {
            var user = await _userManager.FindByIdAsync(userId);
            if (user == null)
                throw new ArgumentException("User not found");

            var listing = new Listing
            {
                Title = dto.Title,
                Description = dto.Description,
                AddressId = dto.AddressId,
                Latitude = dto.Latitude,
                Longitude = dto.Longitude,
                Size = dto.Size,
                GuestsCount = dto.GuestsCount,
                PricePerDay = dto.PricePerDay,
                RealtorId = user.Id,
                StayTypeId = dto.StayTypeId,
                PropertyTypeId = dto.PropertyTypeId,
                CategoryId = dto.CategoryId,
                AllowsChildren = dto.AllowsChildren,
                ProvidesCribs = dto.ProvidesCribs,
                AllowsPets = dto.AllowsPets,
                BathroomsCount = dto.BathroomsCount,
                CheckInFrom = dto.CheckInFrom,
                CheckInTo = dto.CheckInTo,
                CheckOutFrom = dto.CheckOutFrom,
                CheckOutTo = dto.CheckOutTo,
                AcceptLongBookings = dto.AcceptLongBookings,
                AvailableFrom = dto.AvailableFrom,
                IsActive = true,
                CreatedAt = DateTime.UtcNow,
                Photos = dto.PhotoPaths.Select(p => new ListingPhoto { Url = p }).ToList()
            };

            await _listingRepository.AddAsync(listing);
            await _listingRepository.SaveAsync();

            return listing.Id;
        }
    }
}
