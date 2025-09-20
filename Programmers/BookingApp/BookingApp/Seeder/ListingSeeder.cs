using BookingApp.Interfaces;
using BookingApp.Models.Entities;

namespace BookingApp.Seeder
{
    public class ListingSeeder
    {
        private readonly IListingService _listingService;
        private readonly IRepository<Listing> _listingRepository;
        private readonly IRepository<ListingAmenities> _listingAmenitiesRepository;

        public ListingSeeder(
             IListingService listingService,
             IRepository<Listing> listingRepository,
             IRepository<ListingAmenities> listingAmenitiesRepository)
        {
            _listingService = listingService;
            _listingRepository = listingRepository;
            _listingAmenitiesRepository = listingAmenitiesRepository;
        }


        public async Task SeedListingsAsync()
        {
            var listingsData = new[]
            {
                new
                {
                    Title = "Затишна квартира у центрі",
                    Description = "Сучасна квартира з усім необхідним",
                    CountryName = "Україна",
                    RegionName = "Львівська",
                    CityName = "Львів",
                    Street = "Вулиця Франка",
                    ZipCode = "79000",
                    ApartmentInfo = "3 поверх",
                    Latitude = 49.8397,
                    Longitude = 24.0297,
                    Size = 45f,
                    GuestsCount = 3,
                    PricePerDay = 1200m,
                    RealtorId = 1,
                    StayTypeId = 1,
                    PropertyTypeId = 1,
                    CategoryId = 1,
                    AllowsChildren = true,
                    ProvidesCribs = true,
                    AllowsPets = false,
                    BathroomsCount = 1,
                    CheckInFrom = new TimeSpan(14,0,0),
                    CheckInTo = new TimeSpan(22,0,0),
                    CheckOutFrom = new TimeSpan(7,0,0),
                    CheckOutTo = new TimeSpan(12,0,0),
                    AcceptLongBookings = true,
                    BookingDateOption = "AllYear",
                    PhotoUrls = new[] {
                        "images/listings/1-1.jpg",
                        "images/listings/1-2.jpg",
                        "images/listings/1-3.jpg",
                        "images/listings/1-4.jpg",
                        "images/listings/1-5.jpg",
                        "images/listings/1-6.jpg",
                        "images/listings/1-7.jpg",
                    },
                    Bedrooms = new[]
                    {
                        new { BedsCount = 1, RoomType = "Спальня" },
                        new { BedsCount = 1, RoomType = "Вітальня" }
                    },
                    AvailabilityDays = new[] { 0, 7 },
                    AmenitiesIds = new List<int> { 1, 3, 5 }
                },
                new
                {
                    Title = "Сучасна квартира біля Оперного театру",
                    Description = "Комфортна квартира з усім необхідним для відпочинку та роботи",
                    CountryName = "Україна",
                    RegionName = "Львівська",
                    CityName = "Львів",
                    Street = "Вулиця Січових Стрільців",
                    ZipCode = "79007",
                    ApartmentInfo = "5 поверх, ліфт присутній",
                    Latitude = 49.8410,
                    Longitude = 24.0315,
                    Size = 55f,
                    GuestsCount = 4,
                    PricePerDay = 4500m,
                    RealtorId = 2,
                    StayTypeId = 1,
                    PropertyTypeId = 1,
                    CategoryId = 2,
                    AllowsChildren = true,
                    ProvidesCribs = true,
                    AllowsPets = true,
                    BathroomsCount = 2,
                    CheckInFrom = new TimeSpan(15,0,0),
                    CheckInTo = new TimeSpan(21,0,0),
                    CheckOutFrom = new TimeSpan(8,0,0),
                    CheckOutTo = new TimeSpan(11,0,0),
                    AcceptLongBookings = true,
                    BookingDateOption = "AllYear",
                    PhotoUrls = new[] {
                        "images/listings/2-1.jpg",
                        "images/listings/2-2.jpg",
                        "images/listings/2-3.jpg",
                        "images/listings/2-4.jpg",
                        "images/listings/2-5.jpg",
                         "images/listings/2-6.jpg"
                    },
                    Bedrooms = new[]
                    {
                        new { BedsCount = 1, RoomType = "Спальня" },
                        new { BedsCount = 2, RoomType = "Вітальня" }
                    },
                    AvailabilityDays = new[] { 0, 14 },
                    AmenitiesIds = new List<int> { 2, 4, 6, 8 }
                },

            };

            foreach (var item in listingsData)
            {
                var country = await _listingService.GetOrCreateCountryAsync(item.CountryName);
                var region = await _listingService.GetOrCreateRegionAsync(item.RegionName, country.Id);
                var city = await _listingService.GetOrCreateCityAsync(item.CityName, region.Id, item.Latitude, item.Longitude);
                var address = await _listingService.GetOrCreateAddressAsync(
                    item.Street, item.ZipCode, item.ApartmentInfo, city.Id, item.Latitude, item.Longitude);

                var existsListing = await _listingRepository.AnyAsync(l =>
                    l.Title == item.Title && l.AddressId == address.Id);

                if (existsListing)
                    continue;


                var listing = new Listing
                {
                    Title = item.Title,
                    Description = item.Description,
                    AddressId = address.Id,
                    Latitude = item.Latitude,
                    Longitude = item.Longitude,
                    Size = item.Size,
                    GuestsCount = item.GuestsCount,
                    PricePerDay = item.PricePerDay,
                    RealtorId = item.RealtorId,
                    StayTypeId = item.StayTypeId,
                    PropertyTypeId = item.PropertyTypeId,
                    CategoryId = item.CategoryId,
                    AllowsChildren = item.AllowsChildren,
                    ProvidesCribs = item.ProvidesCribs,
                    AllowsPets = item.AllowsPets,
                    BathroomsCount = item.BathroomsCount,
                    CheckInFrom = item.CheckInFrom,
                    CheckInTo = item.CheckInTo,
                    CheckOutFrom = item.CheckOutFrom,
                    CheckOutTo = item.CheckOutTo,
                    AcceptLongBookings = item.AcceptLongBookings,
                    BookingDateOption = item.BookingDateOption,
                    CreatedAt = DateTime.UtcNow,
                    AvailableFrom = DateTime.UtcNow.Date
                };

                foreach (var url in item.PhotoUrls)
                {
                    listing.Photos.Add(new ListingPhoto { Url = url });
                }

                foreach (var bed in item.Bedrooms)
                {
                    listing.Bedrooms.Add(new ListingBedrooms
                    {
                        BedsCount = bed.BedsCount,
                        RoomType = bed.RoomType
                    });
                }

                foreach (var daysOffset in item.AvailabilityDays)
                {
                    var from = DateTime.UtcNow.Date.AddDays(daysOffset);
                    var to = from.AddDays(7);
                    listing.ListingAvailabilities.Add(new ListingAvailability
                    {
                        AvailableFrom = from,
                        AvailableTo = to
                    });
                }

                await _listingRepository.AddAsync(listing);
                await _listingRepository.SaveAsync();

                foreach (var amenityId in item.AmenitiesIds)
                {
                    var existsAmenity = await _listingAmenitiesRepository.AnyAsync(la =>
                        la.ListingId == listing.Id && la.AmenitiesId == amenityId);

                    if (!existsAmenity)
                    {
                        var listingAmenity = new ListingAmenities
                        {
                            ListingId = listing.Id,
                            AmenitiesId = amenityId
                        };
                        await _listingAmenitiesRepository.AddAsync(listingAmenity);
                    }
                }

                await _listingAmenitiesRepository.SaveAsync();
            }
        }
    }
}
