using BookingApp.Interfaces;
using BookingApp.Models.Dtos;
using BookingApp.Models.Entities;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

namespace BookingApp.Services
{
    public class ListingService:IListingService
    {
        private readonly IRepository<Listing> _listingRepository;
        private readonly UserManager<ApplicationUser> _userManager;
        private readonly IRepository<StayTypes> _stayTypesRepository;
        private readonly IRepository<PropertyTypes> _propertyTypesRepo;

        private readonly IRepository<Country> _countryRepo;
        private readonly IRepository<Region> _regionRepo;
        private readonly IRepository<City> _cityRepo;
        private readonly IRepository<Address> _addressRepo;

        public ListingService(
            IRepository<Listing> listingRepository,
            UserManager<ApplicationUser> userManager,
            IRepository<StayTypes> stayTypesRepository,
            IRepository<Country> countryRepo,
            IRepository<Region> regionRepo,
            IRepository<City> cityRepo,
            IRepository<Address> addressRepo,
             IRepository<PropertyTypes> propertyTypesRepo)
        {
            _listingRepository = listingRepository;
            _userManager = userManager;
            _stayTypesRepository = stayTypesRepository;
            _countryRepo = countryRepo;
            _regionRepo = regionRepo;
            _cityRepo = cityRepo;
            _addressRepo = addressRepo;
            _propertyTypesRepo = propertyTypesRepo;
        }
        public async Task<List<PropertyTypes>> GetPropertyTypesAsync()
        {
            return await _propertyTypesRepo.GetAsync();
        }
        public async Task<Country> GetOrCreateCountryAsync(string countryName)
        {
            var country = (await _countryRepo.FindAsync(c => c.Name == countryName)).FirstOrDefault();
            if (country == null)
            {
                country = new Country { Name = countryName };
                await _countryRepo.AddAsync(country);
                await _countryRepo.SaveAsync();
            }
            return country;
        }

        public async Task<Region> GetOrCreateRegionAsync(string regionName, int countryId)
        {
            var region = (await _regionRepo.FindAsync(r => r.Name == regionName && r.CountryId == countryId)).FirstOrDefault();
            if (region == null)
            {
                region = new Region { Name = regionName, CountryId = countryId };
                await _regionRepo.AddAsync(region);
                await _regionRepo.SaveAsync();
            }
            return region;
        }

        public async Task<City> GetOrCreateCityAsync(string cityName, int regionId, double lat, double lon)
        {
            var city = (await _cityRepo.FindAsync(c => c.Name == cityName && c.RegionId == regionId)).FirstOrDefault();
            if (city == null)
            {
                city = new City { Name = cityName, RegionId = regionId, Latitude = lat, Longitude = lon };
                await _cityRepo.AddAsync(city);
                await _cityRepo.SaveAsync();
            }
            return city;
        }

        public async Task<Address> GetOrCreateAddressAsync(string street, string zip, string apartment, int cityId, double lat, double lon)
        {
            var address = (await _addressRepo.FindAsync(a => a.Street == street && a.ZipCode == zip && a.CityId == cityId)).FirstOrDefault();
            if (address == null)
            {
                address = new Address
                {
                    Street = street,
                    ZipCode = zip,
                    ApartmentInfo = apartment,
                    CityId = cityId,
                    Latitude = (float)lat,
                    Longitude = (float)lon,
                    Name = street

                };
                await _addressRepo.AddAsync(address);
                await _addressRepo.SaveAsync();
            }
            return address;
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
