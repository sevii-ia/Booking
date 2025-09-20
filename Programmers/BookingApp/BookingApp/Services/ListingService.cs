using BookingApp.Interfaces;
using BookingApp.Models.Dtos;
using BookingApp.Models.Entities;
using BookingApp.Models.ViewModels;
using BookingApp.Models.Queries;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

namespace BookingApp.Services
{
    public class ListingService : IListingService
    {
        private readonly IRepository<Listing> _listingRepository;
        private readonly UserManager<ApplicationUser> _userManager;
        private readonly IRepository<StayTypes> _stayTypesRepository;
        private readonly IRepository<PropertyTypes> _propertyTypesRepo;

        private readonly IRepository<Country> _countryRepo;
        private readonly IRepository<Region> _regionRepo;
        private readonly IRepository<City> _cityRepo;
        private readonly IRepository<Address> _addressRepo;
        private readonly IRepository<Amenities> _amentitiesRepo;

        private readonly IRepository<ListingBedrooms> _bedroomsRepository;
        private readonly IRepository<ListingAmenities> _amenitiesRepository;
        private readonly IRepository<ListingCategories> _listingCategories;
        private readonly AppDbContext _context;

        public ListingService(
        IRepository<Listing> listingRepository,
        UserManager<ApplicationUser> userManager,
        IRepository<StayTypes> stayTypesRepository,
        IRepository<Country> countryRepo,
        IRepository<Region> regionRepo,
        IRepository<City> cityRepo,
        IRepository<Address> addressRepo,
        IRepository<PropertyTypes> propertyTypesRepo,
        IRepository<ListingBedrooms> bedroomsRepository,
        IRepository<ListingAmenities> amenitiesRepository,
        IRepository<ListingCategories> listingCategories,
        IRepository<Amenities> amentitiesRepo,
        AppDbContext context
            )
        {
            _listingRepository = listingRepository;
            _userManager = userManager;
            _stayTypesRepository = stayTypesRepository;
            _countryRepo = countryRepo;
            _regionRepo = regionRepo;
            _cityRepo = cityRepo;
            _addressRepo = addressRepo;
            _propertyTypesRepo = propertyTypesRepo;
            _bedroomsRepository = bedroomsRepository;
            _amenitiesRepository = amenitiesRepository;
            _listingCategories = listingCategories;
            _amentitiesRepo = amentitiesRepo;
            _context = context;
        }
        public async Task<ListingBookingViewModel?> GetListingForBookingAsync(int listingId)
        {
            var listing = (await _listingRepository.GetAsync(
                l => l.Id == listingId,
                includeProperties: "PropertyType,Address,Address.City,Address.City.Region,Address.City.Region.Country,Photos,Reviews"
            )).FirstOrDefault();

            if (listing == null) return null;

            var rating = listing.Reviews.Any() ? listing.Reviews.Average(r => r.Rating) : 0;
            var ratingText = rating switch
            {
                >= 9 => "Чудово",
                >= 8 => "Дуже добре",
                >= 7 => "Добре",
                >= 6 => "Досить добре",
                > 0 => "Середньо",
                _ => "Немає оцінок"
            };

            return new ListingBookingViewModel
            {
                Id = listing.Id,
                Title = listing.Title,
                PropertyType = listing.PropertyType?.Name ?? "",
                Street = listing.Address.Street,
                City = listing.Address.City.Name,
                Region = listing.Address.City.Region.Name,
                Country = listing.Address.City.Region.Country.Name,
                ZipCode = listing.Address.ZipCode,
                PricePerDay = listing.PricePerDay,
                GuestsCount = listing.GuestsCount,
                ReviewsCount = listing.Reviews.Count,
                Rating = rating,
                RatingText = ratingText,
                PhotosUrls = listing.Photos.Select(p => p.Url).ToList(),
                CheckInFrom = listing.CheckInFrom,
                CheckInTo = listing.CheckInTo,
                CheckOutFrom = listing.CheckOutFrom,
                CheckOutTo = listing.CheckOutTo,
            };

        }






        public async Task DeleteListingAsync(int id)
        {
            _listingRepository.Delete(id);
            await _listingRepository.SaveAsync();
        }


        public async Task UpdateListingAsync(Listing listing)
        {
            await _listingRepository.UpdateAsync(listing);
        }
        public async Task<Listing?> GetListingByIdForHostAsync(int listingId, int hostId)
        {
            var listings = await _listingRepository.GetAsync(
                l => l.Id == listingId && l.RealtorId == hostId,
                includeProperties: "StayType,PropertyType,Category"
            );
            return listings.FirstOrDefault();
        }

        public async Task<List<Amenities>> GetAmenitiesAsync()
        {
            return await _amentitiesRepo.GetAllAsync();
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

            if (dto.Bedrooms != null && dto.Bedrooms.Any())
            {
                foreach (var roomDto in dto.Bedrooms)
                {
                    var bedroom = new ListingBedrooms
                    {
                        ListingId = listing.Id,
                        RoomType = roomDto.RoomType,
                        BedsCount = roomDto.BedsCount
                    };
                    await _bedroomsRepository.AddAsync(bedroom);
                }
                await _bedroomsRepository.SaveAsync();
            }

            if (dto.SelectedAmenitiesIds != null && dto.SelectedAmenitiesIds.Any())
            {
                foreach (var amenityId in dto.SelectedAmenitiesIds)
                {
                    var listingAmenity = new ListingAmenities
                    {
                        ListingId = listing.Id,
                        AmenitiesId = amenityId
                    };
                    await _amenitiesRepository.AddAsync(listingAmenity);
                }
                await _amenitiesRepository.SaveAsync();
            }

            return listing.Id;
        }

        public async Task<List<ListingCategories>> GetListingCategoriesAsync()
        {
            return await _listingCategories.GetAllAsync();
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
        private string NormalizeRegionName(string name)
        {
            if (string.IsNullOrWhiteSpace(name))
                return string.Empty;

            name = name.Trim().ToLower();

            name = name.Replace("область", "")
                       .Replace("обл.", "")
                       .Replace("обл", "");

            return name.Trim();
        }

        public async Task<Region> GetOrCreateRegionAsync(string regionName, int countryId)
        {
            var normalized = NormalizeRegionName(regionName);

            var region = (await _regionRepo.FindAsync(r =>
                r.CountryId == countryId &&
                r.Name.ToLower()
                      .Replace("область", "")
                      .Replace("обл.", "")
                      .Replace("обл", "")
                      .Trim() == normalized
            )).FirstOrDefault();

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
        //public async Task<int> CreateListingAsync(ListingCreationDto dto, string userId)
        //{
        //    var user = await _userManager.FindByIdAsync(userId);
        //    if (user == null)
        //        throw new ArgumentException("User not found");

        //    var listing = new Listing
        //    {
        //        Title = dto.Title,
        //        Description = dto.Description,
        //        AddressId = dto.AddressId,
        //        Latitude = dto.Latitude,
        //        Longitude = dto.Longitude,
        //        Size = dto.Size,
        //        GuestsCount = dto.GuestsCount,
        //        PricePerDay = dto.PricePerDay,
        //        RealtorId = user.Id,
        //        StayTypeId = dto.StayTypeId,
        //        PropertyTypeId = dto.PropertyTypeId,
        //        CategoryId = dto.CategoryId,
        //        AllowsChildren = dto.AllowsChildren,
        //        ProvidesCribs = dto.ProvidesCribs,
        //        AllowsPets = dto.AllowsPets,
        //        BathroomsCount = dto.BathroomsCount,
        //        CheckInFrom = dto.CheckInFrom,
        //        CheckInTo = dto.CheckInTo,
        //        CheckOutFrom = dto.CheckOutFrom,
        //        CheckOutTo = dto.CheckOutTo,
        //        AcceptLongBookings = dto.AcceptLongBookings,
        //        AvailableFrom = dto.AvailableFrom,
        //        IsActive = true,
        //        CreatedAt = DateTime.UtcNow,
        //        Photos = dto.PhotoPaths.Select(p => new ListingPhoto { Url = p }).ToList()
        //    };

        //    await _listingRepository.AddAsync(listing);
        //    await _listingRepository.SaveAsync();

        //    return listing.Id;
        //}

        public async Task<ListingDetailsDto> GetListingDetailsAsync(int listingId)
        {
            // Додаємо логування для діагностики
            Console.WriteLine($"_bedroomsRepository is null: {_bedroomsRepository == null}");
            Console.WriteLine($"_amenitiesRepository is null: {_amenitiesRepository == null}");

            // Завантажуємо основні дані Listing
            var listings = await _listingRepository.GetAsync(
                filter: l => l.Id == listingId,
                includeProperties: "Photos,Reviews.Client,Address.City.Region.Country,Realtor,PropertyType,StayType,Category");

            var listing = listings.FirstOrDefault();
            if (listing == null)
                throw new ArgumentException("Listing not found");

            // Завантажуємо спальні
            var bedrooms = await _bedroomsRepository.GetAsync(
                filter: b => b.ListingId == listingId);

            // Завантажуємо зручності
            var amenities = await _amenitiesRepository.GetAsync(
                filter: la => la.ListingId == listingId,
                includeProperties: "Amenities");

            var listingDto = new ListingDetailsDto
            {
                Id = listing.Id,
                Title = listing.Title ?? string.Empty,
                Description = listing.Description ?? string.Empty,
                PricePerDay = listing.PricePerDay,
                GuestsCount = listing.GuestsCount,
                AllowsChildren = listing.AllowsChildren,
                ProvidesCribs = listing.ProvidesCribs,
                AllowsPets = listing.AllowsPets,
                BathroomsCount = listing.BathroomsCount ?? 0,
                Size = listing.Size,
                CheckInFrom = listing.CheckInFrom,
                CheckInTo = listing.CheckInTo,
                CheckOutFrom = listing.CheckOutFrom,
                CheckOutTo = listing.CheckOutTo,
                AcceptLongBookings = listing.AcceptLongBookings,
                AvailableFrom = listing.AvailableFrom,
                CityName = listing.Address?.City?.Name ?? string.Empty,
                CountryName = listing.Address?.City?.Region?.Country?.Name ?? string.Empty,
                RegionName = listing.Address?.City?.Region?.Name ?? string.Empty,
                AddressStreet = listing.Address?.Street ?? string.Empty,
                RealtorName = $"{listing.Realtor?.FirstName} {listing.Realtor?.LastName}".Trim() ?? string.Empty,
                PhotoUrls = listing.Photos?.Select(p => p.Url).ToList() ?? new List<string>(),
                AverageRating = listing.Reviews.Any() ? listing.Reviews.Average(r => r.Rating) : null,
                Reviews = listing.Reviews.Select(r => new ReviewDto
                {
                    Id = r.Id,
                    Rating = r.Rating,
                    Comment = r.Comment ?? string.Empty,
                    ClientName = $"{r.Client?.FirstName} {r.Client?.LastName}".Trim() ?? string.Empty,
                    CreatedAt = r.CreatedAt
                }).ToList(),
                PropertyType = listing.PropertyType?.Name ?? string.Empty,
                StayType = listing.StayType?.Name ?? string.Empty,
                Category = listing.Category?.Name ?? string.Empty,
                Amenities = amenities.Select(la => la.Amenities?.Name).Where(name => !string.IsNullOrEmpty(name)).ToList() ?? new List<string>(),
                Bedrooms = bedrooms.Select(b => new BedroomDto
                {
                    RoomType = b.RoomType ?? string.Empty,
                    BedsCount = b.BedsCount
                }).ToList() ?? new List<BedroomDto>()
            };

            return listingDto;
        }
        public async Task<List<Listing>> SearchListingsAsync(ListingSearchQuery query)
        {
            var q = _context.Listings
                .Include(l => l.Address).ThenInclude(a => a.City).ThenInclude(c => c.Region).ThenInclude(r => r.Country)
                .Include(l => l.PropertyType)
                .Include(l => l.Category)
                .Include(l => l.Bedrooms)
                .Include(l => l.Reviews)
                .Include(l => l.Photos)
                .Include(l => l.ListingAmenities).ThenInclude(la => la.Amenities)
                .AsQueryable();

            if (!string.IsNullOrWhiteSpace(query.City))
                q = q.Where(l => l.Address.City.Name == query.City);

            if (query.MinPrice.HasValue)
                q = q.Where(l => l.PricePerDay >= query.MinPrice.Value);

            if (query.MaxPrice.HasValue)
                q = q.Where(l => l.PricePerDay <= query.MaxPrice.Value);

            if (query.Types?.Any() == true)
                q = q.Where(l => query.Types.Contains(l.PropertyType.Name));

            if (query.Categories?.Any() == true)
                q = q.Where(l => query.Categories.Contains(l.Category.Name));

            if (query.Bedrooms.HasValue)
                q = q.Where(l => l.Bedrooms.Count == query.Bedrooms.Value);

            if (query.Bathrooms.HasValue)
                q = q.Where(l => l.BathroomsCount == query.Bathrooms.Value);

            if (query.Amenities?.Any() == true)
                q = q.Where(l => l.ListingAmenities.Any(a => query.Amenities.Contains(a.Amenities.Name)));

            if (query.MinRating.HasValue)
                q = q.Where(l => l.Reviews.Any() && l.Reviews.Average(r => r.Rating) >= query.MinRating.Value);

            q = query.SortBy switch
            {
                "priceAsc" => q.OrderBy(l => l.PricePerDay),
                "priceDesc" => q.OrderByDescending(l => l.PricePerDay),
                "ratingDesc" => q.OrderByDescending(l => l.Reviews.Any() ? l.Reviews.Average(r => r.Rating) : 0),
                _ => q.OrderBy(l => l.Id)
            };

            return await q
                .Skip((query.Page - 1) * query.PageSize)
                .Take(query.PageSize)
                .ToListAsync();
        }

        // ------------------ ДОВІДКОВІ ДАНІ ДЛЯ ФІЛЬТРІВ ------------------
        public async Task<decimal> GetMinPriceAsync()
        {
            var prices = await _context.Listings.Select(l => l.PricePerDay).ToListAsync();
            return prices.Any() ? prices.Min() : 0;
        }

        public async Task<decimal> GetMaxPriceAsync()
        {
            var prices = await _context.Listings.Select(l => l.PricePerDay).ToListAsync();
            return prices.Any() ? prices.Max() : 0;
        }

        public async Task<List<string>> GetAllCitiesAsync()
        {
            return await _context.Listings
                .Include(l => l.Address).ThenInclude(a => a.City)
                .Where(l => l.Address != null && l.Address.City != null)
                .Select(l => l.Address.City.Name)
                .Distinct()
                .OrderBy(n => n)
                .ToListAsync();
        }

        public async Task<List<int>> GetBedroomCountsAsync()
        {
            return await _context.Listings
                .Include(l => l.Bedrooms)
                .Select(l => l.Bedrooms.Count)
                .Distinct()
                .OrderBy(c => c)
                .ToListAsync();
        }

        public async Task<List<int>> GetBathroomCountsAsync()
        {
            return await _context.Listings
                .Select(l => l.BathroomsCount ?? 0)
                .Distinct()
                .OrderBy(c => c)
                .ToListAsync();
        }
    }
}