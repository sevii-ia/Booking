using Microsoft.EntityFrameworkCore;
using BookingApp.Models.Entities;
using System;
using Microsoft.AspNetCore.Identity;
using BookingApp.Interfaces;

namespace BookingApp.Seeder
{
    public static class DbSeeder
    {
        public static async Task SeedListingsAsync(IServiceProvider services)
        {
            var listingService = services.GetRequiredService<IListingService>();
            var listingRepository = services.GetRequiredService<IRepository<Listing>>();
            var listingAmenitiesRepository = services.GetRequiredService<IRepository<ListingAmenities>>();

            var seeder = new ListingSeeder(listingService, listingRepository, listingAmenitiesRepository);
            await seeder.SeedListingsAsync();
        }

        public static async Task SeedUsersAsync(IServiceProvider services)
        {
            var userManager = services.GetRequiredService<UserManager<ApplicationUser>>();

            if (!userManager.Users.Any(u => u.UserName == "realtor_lviv"))
            {
                var realtor = new ApplicationUser
                {
                    Id = 1,
                    UserName = "realtor_lviv",
                    Email = "realtor.lviv@example.com",
                    FirstName = "Іван",
                    LastName = "Львівський",
                    PhoneNumber = "+380501112233"
                };

                await userManager.CreateAsync(realtor, "YourSecurePassword123!");
            }

            var adminEmail = "admin@livo.com";
            var adminUser = await userManager.FindByEmailAsync(adminEmail);

            if (adminUser == null)
            {
                var newAdmin = new ApplicationUser
                {
                    UserName = "admin",
                    Email = adminEmail,
                    EmailConfirmed = true,
                    FirstName = "Admin",
                    LastName = "Booking",
                    PhoneNumber = "+380111111111"
                };

                var result = await userManager.CreateAsync(newAdmin, "Admin123!");
                if (result.Succeeded)
                {
                    await userManager.AddToRoleAsync(newAdmin, "Admin");
                }
            }
        }

public static void SeedData(this ModelBuilder modelBuilder)
        {
            // 1. Countries
            modelBuilder.Entity<Country>().HasData(
                new Country { Id = 1, Name = "Україна" }
            );

            // 2. Regions
            modelBuilder.Entity<Region>().HasData(
                new Region { Id = 1, Name = "Львівська обл", CountryId = 1 },
                new Region { Id = 2, Name = "Івано-Франківська обл", CountryId = 1 },
                new Region { Id = 3, Name = "Київська обл", CountryId = 1 }
            );

            // 3. Cities
            modelBuilder.Entity<City>().HasData(
                new City { Id = 1, Name = "Львів", RegionId = 1, Latitude = 49.8397, Longitude = 24.0297 },
                new City { Id = 2, Name = "Дрогобич", RegionId = 1, Latitude = 49.3528, Longitude = 23.5012 },
                new City { Id = 3, Name = "Івано-Франківськ", RegionId = 2, Latitude = 48.9215, Longitude = 24.7097 },
                new City { Id = 4, Name = "Коломия", RegionId = 2, Latitude = 48.5337, Longitude = 25.0334 },
                new City { Id = 5, Name = "Київ", RegionId = 3, Latitude = 50.4501, Longitude = 30.5234 },
                new City { Id = 6, Name = "Біла Церква", RegionId = 3, Latitude = 49.7965, Longitude = 30.1156 }
            );

            // 4. CityPhotos
            modelBuilder.Entity<CityPhoto>().HasData(
                new CityPhoto { Id = 1, CityId = 1, Url = "images/ui/images/cities/lviv.jpg" },
                new CityPhoto { Id = 2, CityId = 2, Url = "images/ui/images/cities/drohobych.jpg" },
                new CityPhoto { Id = 3, CityId = 3, Url = "images/ui/images/cities/ivano-frankivsk.jpg" },
                new CityPhoto { Id = 4, CityId = 4, Url = "images/ui/images/cities/kolomyia.jpg" },
                new CityPhoto { Id = 5, CityId = 5, Url = "images/ui/images/cities/kyiv.jpg" },
                new CityPhoto { Id = 6, CityId = 6, Url = "images/ui/images/cities/bila-tserkva.jpg" }
            );

            //            // 5. Amenities
            modelBuilder.Entity<Amenities>().HasData(
                new Amenities { Id = 1, Name = "Кондиціонер" },
                new Amenities { Id = 2, Name = "Опалення" },
                new Amenities { Id = 3, Name = "Безкоштовний Wi-Fi" },
                new Amenities { Id = 4, Name = "Кухня" },
                new Amenities { Id = 5, Name = "Пральна машина" },
                new Amenities { Id = 6, Name = "Телевізор" },
                new Amenities { Id = 7, Name = "Сніданок включено" },
                new Amenities { Id = 8, Name = "Парковка для гостей" }
            );

            // 6. PropertyTypes
            modelBuilder.Entity<PropertyTypes>().HasData(
                new PropertyTypes { Id = 1, Name = "Будинок", Description = "Окрема будівля" },
                new PropertyTypes { Id = 2, Name = "Апартаменти", Description = "Квартира в будинку" },
                new PropertyTypes { Id = 3, Name = "Готель", Description = "Готельний номер" },
                new PropertyTypes { Id = 4, Name = "Хостел", Description = "Хостел" }
            );

            // 7. StayTypes
            modelBuilder.Entity<StayTypes>().HasData(
                new StayTypes { Id = 1, Name = "Помешкання повністю" },
                new StayTypes { Id = 2, Name = "Приватна кімната" },
                new StayTypes { Id = 3, Name = "Спільна кімната" },
                new StayTypes { Id = 4, Name = "Кімната в готелі" }
            );

            // 8. ListingCategories
            modelBuilder.Entity<ListingCategories>().HasData(
                new ListingCategories { Id = 1, Name = "Вілла", Description = "Розкішна окрема будівля" },
                new ListingCategories { Id = 2, Name = "Шале", Description = "Гірський будинок" },
                new ListingCategories { Id = 3, Name = "Курортний готель", Description = "Готель для відпочинку" }
            );

            // 9. ApplicationUsers (Realtors and Clients)
            modelBuilder.Entity<ApplicationUser>().HasData(
                new ApplicationUser
                {
                    Id = 1,
                    UserName = "realtor_lviv",
                    Email = "realtor.lviv@example.com",
                    EmailConfirmed = true,
                    PhoneNumber = "+380501112233",
                    FirstName = "Іван",
                    LastName = "Львівський",
                    Birthday = new DateTime(1985, 3, 12),
                    Citizenship = "Україна",
                    Sex = "Чоловік",
                    CreatedAt = new DateTime(2025, 8, 11),
                    IsBlocked = false
                },
                new ApplicationUser
                {
                    Id = 2,
                    UserName = "realtor_kyiv",
                    Email = "realtor.kyiv@example.com",
                    EmailConfirmed = true,
                    PhoneNumber = "+380672223344",
                    FirstName = "Олена",
                    LastName = "Київська",
                    Birthday = new DateTime(1990, 7, 22),
                    Citizenship = "Україна",
                    Sex = "Жінка",
                    CreatedAt = new DateTime(2025, 8, 11),
                    IsBlocked = false
                },
                new ApplicationUser
                {
                    Id = 3,
                    UserName = "client1",
                    Email = "client1@example.com",
                    EmailConfirmed = true,
                    PhoneNumber = "+380931112233",
                    FirstName = "Петро",
                    LastName = "Клієнт",
                    Birthday = new DateTime(1995, 11, 1),
                    Citizenship = "Україна",
                    Sex = "Чоловік",
                    CreatedAt = new DateTime(2025, 8, 11),
                    IsBlocked = false
                },
                new ApplicationUser
                {
                    Id = 4,
                    UserName = "client2",
                    Email = "client2@example.com",
                    EmailConfirmed = true,
                    PhoneNumber = "+380991234567",
                    FirstName = "Анна",
                    LastName = "Клієнтка",
                    Birthday = new DateTime(1993, 5, 15),
                    Citizenship = "Україна",
                    Sex = "Жінка",
                    CreatedAt = new DateTime(2025, 8, 11),
                    IsBlocked = false
                }
            );

            // 10. Addresses (linked to Cities)
            modelBuilder.Entity<Address>().HasData(
                // Lviv.
                new Address { Id = 1, Name = "Площа Ринок, 1", Street = "Площа Ринок", ZipCode = "79000", ApartmentInfo = "1 поверх", CityId = 1, Latitude = 49.8419f, Longitude = 24.0315f },
                new Address { Id = 2, Name = "вул. Валова, 10", Street = "Валова", ZipCode = "79000", ApartmentInfo = "3 поверх", CityId = 1, Latitude = 49.8413f, Longitude = 24.0307f },
                new Address { Id = 3, Name = "вул. Друкарська, 7", Street = "Друкарська", ZipCode = "79000", ApartmentInfo = "2 поверх", CityId = 1, Latitude = 49.8431f, Longitude = 24.0284f },

                // Ivano-Frankivsk.
                new Address { Id = 4, Name = "вул. Незалежності, 15", Street = "Незалежності", ZipCode = "76000", ApartmentInfo = "4 поверх", CityId = 3, Latitude = 48.9220f, Longitude = 24.7100f },
                new Address { Id = 5, Name = "вул. Мазепи, 22", Street = "Мазепи", ZipCode = "76000", ApartmentInfo = "1 поверх", CityId = 3, Latitude = 48.9235f, Longitude = 24.7087f },

                // Kyiv.
                new Address { Id = 6, Name = "Хрещатик, 22", Street = "Хрещатик", ZipCode = "01001", ApartmentInfo = "5 поверх", CityId = 5, Latitude = 50.4477f, Longitude = 30.5196f },
                new Address { Id = 7, Name = "вул. Сагайдачного, 10", Street = "Сагайдачного", ZipCode = "01002", ApartmentInfo = "10 поверх", CityId = 5, Latitude = 50.4490f, Longitude = 30.5169f }
            );

            // 11. Listings (5-6 per city approx)
            modelBuilder.Entity<Listing>().HasData(
                // Lviv listings.
                new Listing
                {
                    Id = 1,
                    Title = "Готель Львівський",
                    Description = "Комфортний готель у центрі Львова",
                    AddressId = 1,
                    Latitude = 49.8419,
                    Longitude = 24.0315,
                    Size = 40,
                    GuestsCount = 2,
                    PricePerDay = 1200m,
                    IsActive = true,
                    CreatedAt = new DateTime(2025, 8, 11),
                    RealtorId = 1,
                    StayTypeId = 4,
                    PropertyTypeId = 3,
                    CategoryId = 3,
                    AllowsChildren = true,
                    ProvidesCribs = true,
                    AllowsPets = false,
                    BathroomsCount = 1,
                    CheckInFrom = new TimeSpan(14, 0, 0),
                    CheckInTo = new TimeSpan(22, 0, 0),
                    CheckOutFrom = new TimeSpan(7, 0, 0),
                    CheckOutTo = new TimeSpan(11, 0, 0),
                    AcceptLongBookings = true,
                    AvailableFrom = new DateTime(2025, 8, 17)
                },
                new Listing
                {
                    Id = 2,
                    Title = "Апартаменти на Валова",
                    Description = "Затишні апартаменти з усіма зручностями",
                    AddressId = 2,
                    Latitude = 49.8413,
                    Longitude = 24.0307,
                    Size = 55,
                    GuestsCount = 4,
                    PricePerDay = 1800m,
                    IsActive = true,
                    CreatedAt = new DateTime(2025, 8, 11),
                    RealtorId = 1,
                    StayTypeId = 1,
                    PropertyTypeId = 2,
                    CategoryId = 1,
                    AllowsChildren = true,
                    ProvidesCribs = false,
                    AllowsPets = true,
                    BathroomsCount = 2,
                    CheckInFrom = new TimeSpan(15, 0, 0),
                    CheckInTo = new TimeSpan(21, 0, 0),
                    CheckOutFrom = new TimeSpan(7, 0, 0),
                    CheckOutTo = new TimeSpan(11, 0, 0),
                    AcceptLongBookings = false,
                    AvailableFrom = new DateTime(2025, 8, 17)
                },
                new Listing
                {
                    Id = 3,
                    Title = "Вілла біля Площі Ринок",
                    Description = "Простора вілла з приватним двором",
                    AddressId = 3,
                    Latitude = 49.8431,
                    Longitude = 24.0284,
                    Size = 120,
                    GuestsCount = 8,
                    PricePerDay = 4000m,
                    IsActive = true,
                    CreatedAt = new DateTime(2025, 8, 11),
                    RealtorId = 1,
                    StayTypeId = 1,
                    PropertyTypeId = 1,
                    CategoryId = 1,
                    AllowsChildren = true,
                    ProvidesCribs = true,
                    AllowsPets = true,
                    BathroomsCount = 3,
                    CheckInFrom = new TimeSpan(13, 0, 0),
                    CheckInTo = new TimeSpan(20, 0, 0),
                    CheckOutFrom = new TimeSpan(8, 0, 0),
                    CheckOutTo = new TimeSpan(12, 0, 0),
                    AcceptLongBookings = true,
                    AvailableFrom = new DateTime(2025, 8, 17)
                },

                // Ivano-Frankivsk listings.
                new Listing
                {
                    Id = 4,
                    Title = "Готель Івано-Франківськ",
                    Description = "Зручний готель біля центру міста",
                    AddressId = 4,
                    Latitude = 48.9220,
                    Longitude = 24.7100,
                    Size = 35,
                    GuestsCount = 2,
                    PricePerDay = 900m,
                    IsActive = true,
                    CreatedAt = new DateTime(2025, 8, 11),
                    RealtorId = 2,
                    StayTypeId = 4,
                    PropertyTypeId = 3,
                    CategoryId = 3,
                    AllowsChildren = true,
                    ProvidesCribs = false,
                    AllowsPets = false,
                    BathroomsCount = 1,
                    CheckInFrom = new TimeSpan(14, 0, 0),
                    CheckInTo = new TimeSpan(22, 0, 0),
                    CheckOutFrom = new TimeSpan(7, 0, 0),
                    CheckOutTo = new TimeSpan(11, 0, 0),
                    AcceptLongBookings = false,
                    AvailableFrom = new DateTime(2025, 8, 17)
                },
                new Listing
                {
                    Id = 5,
                    Title = "Апартаменти на Незалежності",
                    Description = "Сучасні апартаменти з видом на парк",
                    AddressId = 5,
                    Latitude = 48.9235,
                    Longitude = 24.7087,
                    Size = 50,
                    GuestsCount = 3,
                    PricePerDay = 1200m,
                    IsActive = true,
                    CreatedAt = new DateTime(2025, 8, 11),
                    RealtorId = 2,
                    StayTypeId = 1,
                    PropertyTypeId = 2,
                    CategoryId = 2,
                    AllowsChildren = true,
                    ProvidesCribs = false,
                    AllowsPets = true,
                    BathroomsCount = 1,
                    CheckInFrom = new TimeSpan(15, 0, 0),
                    CheckInTo = new TimeSpan(21, 0, 0),
                    CheckOutFrom = new TimeSpan(7, 0, 0),
                    CheckOutTo = new TimeSpan(11, 0, 0),
                    AcceptLongBookings = true,
                    AvailableFrom = new DateTime(2025, 8, 17)
                },

                // Kyiv listings.
                new Listing
                {
                    Id = 6,
                    Title = "Готель Київ Плаза",
                    Description = "Стильний готель у центрі Києва",
                    AddressId = 6,
                    Latitude = 50.4477,
                    Longitude = 30.5196,
                    Size = 45,
                    GuestsCount = 2,
                    PricePerDay = 2200m,
                    IsActive = true,
                    CreatedAt = new DateTime(2025, 8, 11),
                    RealtorId = 2,
                    StayTypeId = 4,
                    PropertyTypeId = 3,
                    CategoryId = 3,
                    AllowsChildren = true,
                    ProvidesCribs = true,
                    AllowsPets = false,
                    BathroomsCount = 1,
                    CheckInFrom = new TimeSpan(14, 0, 0),
                    CheckInTo = new TimeSpan(23, 0, 0),
                    CheckOutFrom = new TimeSpan(7, 0, 0),
                    CheckOutTo = new TimeSpan(11, 0, 0),
                    AcceptLongBookings = false,
                    AvailableFrom = new DateTime(2025, 8, 17)
                },
                new Listing
                {
                    Id = 7,
                    Title = "Апартаменти на Сагайдачного",
                    Description = "Затишні апартаменти в центрі Києва",
                    AddressId = 7,
                    Latitude = 50.4490,
                    Longitude = 30.5169,
                    Size = 60,
                    GuestsCount = 4,
                    PricePerDay = 1800m,
                    IsActive = true,
                    CreatedAt = new DateTime(2025, 8, 11),
                    RealtorId = 2,
                    StayTypeId = 1,
                    PropertyTypeId = 2,
                    CategoryId = 1,
                    AllowsChildren = true,
                    ProvidesCribs = false,
                    AllowsPets = true,
                    BathroomsCount = 2,
                    CheckInFrom = new TimeSpan(15, 0, 0),
                    CheckInTo = new TimeSpan(22, 0, 0),
                    CheckOutFrom = new TimeSpan(7, 0, 0),
                    CheckOutTo = new TimeSpan(11, 0, 0),
                    AcceptLongBookings = true,
                    AvailableFrom = new DateTime(2025, 8, 17)
                }
            );

            // 12. ListingPhotos
            modelBuilder.Entity<ListingPhoto>().HasData(
                // Lviv.
                new ListingPhoto { Id = 1, ListingId = 1, Url = "images/listings/lviv-hotel.jpg" },
                new ListingPhoto { Id = 2, ListingId = 2, Url = "images/listings/lviv-apartment.jpg" },
                new ListingPhoto { Id = 3, ListingId = 3, Url = "images/listings/lviv-villa.jpg" },

                // Ivano-Frankivsk.
                new ListingPhoto { Id = 4, ListingId = 4, Url = "images/listings/if-hotel.jpg" },
                new ListingPhoto { Id = 5, ListingId = 5, Url = "images/listings/if-apartment.jpg" },

                // Kyiv.
                new ListingPhoto { Id = 6, ListingId = 6, Url = "images/listings/kyiv-hotel.jpg" },
                new ListingPhoto { Id = 7, ListingId = 7, Url = "images/listings/kyiv-apartment.jpg" }
            );

            // 13. ListingBedrooms
            modelBuilder.Entity<ListingBedrooms>().HasData(
                new ListingBedrooms { Id = 1, ListingId = 1, RoomType = "Вітальня", BedsCount = 1 },
                new ListingBedrooms { Id = 2, ListingId = 1, RoomType = "Спальня", BedsCount = 1 },
                new ListingBedrooms { Id = 3, ListingId = 2, RoomType = "Спальня", BedsCount = 2 },
                new ListingBedrooms { Id = 4, ListingId = 3, RoomType = "Спальня", BedsCount = 3 },
                new ListingBedrooms { Id = 5, ListingId = 3, RoomType = "Вітальня", BedsCount = 1 },
                new ListingBedrooms { Id = 6, ListingId = 4, RoomType = "Спальня", BedsCount = 1 },
                new ListingBedrooms { Id = 7, ListingId = 5, RoomType = "Спальня", BedsCount = 2 },
                new ListingBedrooms { Id = 8, ListingId = 6, RoomType = "Вітальня", BedsCount = 1 },
                new ListingBedrooms { Id = 9, ListingId = 7, RoomType = "Спальня", BedsCount = 2 }
            );

            // 14. ListingAmenities
            modelBuilder.Entity<ListingAmenities>().HasData(
                new ListingAmenities { Id = 1, ListingId = 1, AmenitiesId = 1 },
                new ListingAmenities { Id = 2, ListingId = 1, AmenitiesId = 3 },
                new ListingAmenities { Id = 3, ListingId = 2, AmenitiesId = 2 },
                new ListingAmenities { Id = 4, ListingId = 2, AmenitiesId = 4 },
                new ListingAmenities { Id = 5, ListingId = 3, AmenitiesId = 5 },
                new ListingAmenities { Id = 6, ListingId = 3, AmenitiesId = 6 },
                new ListingAmenities { Id = 7, ListingId = 4, AmenitiesId = 1 },
                new ListingAmenities { Id = 8, ListingId = 5, AmenitiesId = 3 },
                new ListingAmenities { Id = 9, ListingId = 6, AmenitiesId = 2 },
                new ListingAmenities { Id = 10, ListingId = 7, AmenitiesId = 4 }
            );

            // 15. ListingAvailability
            modelBuilder.Entity<ListingAvailability>().HasData(
            new ListingAvailability { Id = 1, ListingId = 1, AvailableFrom = new DateTime(2025, 8, 12), AvailableTo = new DateTime(2026, 8, 11) },
            new ListingAvailability { Id = 2, ListingId = 2, AvailableFrom = new DateTime(2025, 8, 16), AvailableTo = new DateTime(2026, 8, 11) },
            new ListingAvailability { Id = 3, ListingId = 3, AvailableFrom = new DateTime(2025, 8, 21), AvailableTo = new DateTime(2026, 8, 11) },
            new ListingAvailability { Id = 4, ListingId = 4, AvailableFrom = new DateTime(2025, 8, 14), AvailableTo = new DateTime(2026, 8, 11) },
            new ListingAvailability { Id = 5, ListingId = 5, AvailableFrom = new DateTime(2025, 8, 18), AvailableTo = new DateTime(2026, 8, 11) },
            new ListingAvailability { Id = 6, ListingId = 6, AvailableFrom = new DateTime(2025, 8, 13), AvailableTo = new DateTime(2026, 8, 11) },
            new ListingAvailability { Id = 7, ListingId = 7, AvailableFrom = new DateTime(2025, 8, 17), AvailableTo = new DateTime(2026, 8, 11) }
        );

            // 16. Bookings
            //modelBuilder.Entity<Booking>().HasData(
            //    new Booking
            //    {
            //        Id = 1,
            //        ListingId = 1,
            //        ClientId = 3,
            //        CheckInDate = new TimeSpan(2025, 09, 01, 14, 0, 0).Subtract(new TimeSpan(2025, 09, 01, 0, 0, 0)), // workaround for TimeSpan date: TimeSpan stores time only; you might need to adjust to DateTime or mapping
            //        CheckOutDate = new TimeSpan(2025, 09, 06, 11, 0, 0).Subtract(new TimeSpan(2025, 09, 06, 0, 0, 0)),
            //        Status = BookingStatus.Confirmed,
            //        CreatedAt = new DateTime(2025, 8, 11)
            //    },
            //    new Booking
            //    {
            //        Id = 2,
            //        ListingId = 2,
            //        ClientId = 4,
            //        CheckInDate = new TimeSpan(2025, 09, 15, 14, 0, 0).Subtract(new TimeSpan(2025, 09, 15, 0, 0, 0)),
            //        CheckOutDate = new TimeSpan(2025, 09, 20, 11, 0, 0).Subtract(new TimeSpan(2025, 09, 20, 0, 0, 0)),
            //        Status = BookingStatus.Pending,
            //        CreatedAt = new DateTime(2025, 8, 11)
            //    }
            //);

            // 17. RealtorRatings
            modelBuilder.Entity<RealtorRating>().HasData(
                new RealtorRating
                {
                    Id = 1,
                    RealtorId = 1,
                    ClientId = 3,
                    Rating = 5,
                    Comment = "Дуже професійно!",
                    CreatedAt = new DateTime(2025, 8, 11)
                },
                new RealtorRating
                {
                    Id = 2,
                    RealtorId = 2,
                    ClientId = 4,
                    Rating = 4,
                    Comment = "Все було добре.",
                    CreatedAt = new DateTime(2025, 8, 11)
                }
            );

            // 18. Reviews
            modelBuilder.Entity<Review>().HasData(
                new Review
                {
                    Id = 1,
                    ListingId = 1,
                    ClientId = 3,
                    Rating = 5,
                    Comment = "Неймовірний відпочинок!",
                    CreatedAt = new DateTime(2025, 8, 11)
                },
                new Review
                {
                    Id = 2,
                    ListingId = 2,
                    ClientId = 4,
                    Rating = 4,
                    Comment = "Зручно та чисто.",
                    CreatedAt = new DateTime(2025, 8, 11)
                }
            );
        }
   
    
    
    
    }
}
