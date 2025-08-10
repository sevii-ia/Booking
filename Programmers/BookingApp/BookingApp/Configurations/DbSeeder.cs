//using Microsoft.EntityFrameworkCore;
//using BookingApp.Models.Entities;
//using System;

//namespace BookingApp.Configurations
//{
//    public static class DbSeeder
//    {
//        public static void SeedData(this ModelBuilder modelBuilder)
//        {
//            // 1. Countries
//            modelBuilder.Entity<Country>().HasData(
//                new Country { Id = 1, Name = "Україна" },
//                new Country { Id = 2, Name = "USA" },
//                new Country { Id = 3, Name = "Germany" }
//            );

//            // 2. Regions (Oblast)
//            modelBuilder.Entity<Region>().HasData(
//                new Region { Id = 1, Name = "Львівська обл", CountryId = 1 },
//                new Region { Id = 2, Name = "Івано-Франківська обл", CountryId = 1 },
//                new Region { Id = 3, Name = "Київська обл", CountryId = 1 }
//            );

//            // 3. Cities
//            modelBuilder.Entity<City>().HasData(
//                new City { Id = 1, Name = "Львів", RegionId = 1 },
//                new City { Id = 2, Name = "Івано-Франківськ", RegionId = 2 },
//                new City { Id = 3, Name = "Київ", RegionId = 3 }
//            );

//            // 4. City Photos
//            modelBuilder.Entity<CityPhoto>().HasData(
//                new CityPhoto { Id = 1, CityId = 1, Url = "images/ui/images/cities/lviv.jpg" },
//                new CityPhoto { Id = 2, CityId = 2, Url = "images/ui/images/cities/ivano-frankivsk.jpg" },
//                new CityPhoto { Id = 3, CityId = 3, Url = "images/ui/images/cities/kyiv.jpg" }
//            );

//            // 5. Amenities
//            modelBuilder.Entity<Amenities>().HasData(
//                new Amenities { Id = 1, Name = "Кондиціонер" },
//                new Amenities { Id = 2, Name = "Опалення" },
//                new Amenities { Id = 3, Name = "Безкоштовний Wi-Fi" },
//                new Amenities { Id = 4, Name = "Кухня" },
//                new Amenities { Id = 5, Name = "Пральна машина" },
//                new Amenities { Id = 6, Name = "Телевізор" },
//                new Amenities { Id = 7, Name = "Сніданок включено" },
//                new Amenities { Id = 8, Name = "Парковка для гостей" }
//            );

//            // 6. Property Types
//            modelBuilder.Entity<PropertyTypes>().HasData(
//                new PropertyTypes { Id = 1, Name = "Будинок" },
//                new PropertyTypes { Id = 2, Name = "Апартаменти" },
//                new PropertyTypes { Id = 3, Name = "Готель" },
//                new PropertyTypes { Id = 4, Name = "Хостел" }
//            );

//            // 7. Stay Types
//            modelBuilder.Entity<StayTypes>().HasData(
//                new StayTypes { Id = 1, Name = "Помешкання повністю" },
//                new StayTypes { Id = 2, Name = "Приватна кімната" },
//                new StayTypes { Id = 3, Name = "Спільна кімната" },
//                new StayTypes { Id = 4, Name = "Кімната в готелі" }
//            );

//            // 8. Listing Categories
//            modelBuilder.Entity<ListingCategories>().HasData(
//                new ListingCategories { Id = 1, Name = "Вілла" },
//                new ListingCategories { Id = 2, Name = "Шале" },
//                new ListingCategories { Id = 3, Name = "Курортний готель" }
//            );

//            // 9. Listings
//            modelBuilder.Entity<Listing>().HasData(
//                new Listing
//                {
//                    Id = 1,
//                    Name = "Гранд Готель Львів",
//                    Description = "Розкішний 5-зірковий готель у центрі Львова",
//                    CityId = 1,
//                    PropertyTypeId = 3,
//                    StayTypeId = 4,
//                    ListingCategoryId = 3,
//                    PricePerNight = 2000m,
//                    Size = 45,
//                    Latitude = 49.8419,
//                    Longitude = 24.0315,
//                    AcceptLongBookings = true,
//                    CreatedAt = DateTime.UtcNow
//                },
//                new Listing
//                {
//                    Id = 2,
//                    Name = "Апартаменти в центрі Києва",
//                    Description = "Сучасні апартаменти біля Майдану Незалежності",
//                    CityId = 3,
//                    PropertyTypeId = 2,
//                    StayTypeId = 1,
//                    ListingCategoryId = 1,
//                    PricePerNight = 1500m,
//                    Size = 60,
//                    Latitude = 50.4536,
//                    Longitude = 30.5164,
//                    AcceptLongBookings = false,
//                    CreatedAt = DateTime.UtcNow
//                }
//            );

//            // 10. Listing Photos
//            modelBuilder.Entity<ListingPhoto>().HasData(
//                new ListingPhoto { Id = 1, ListingId = 1, Url = "images/listings/grand-hotel-lviv.jpg" },
//                new ListingPhoto { Id = 2, ListingId = 2, Url = "images/listings/kyiv-apartment.jpg" }
//            );

//            // 11. Listing Bedrooms
//            modelBuilder.Entity<ListingBedrooms>().HasData(
//                new ListingBedrooms { Id = 1, ListingId = 1, RoomType = "Вітальня", Count = 1 },
//                new ListingBedrooms { Id = 2, ListingId = 1, RoomType = "Спальня", Count = 2 },
//                new ListingBedrooms { Id = 3, ListingId = 2, RoomType = "Спальня", Count = 1 }
//            );

//            // 12. Listing Availability
//            modelBuilder.Entity<ListingAvailability>().HasData(
//                new ListingAvailability { Id = 1, ListingId = 1, Date = DateTime.UtcNow.Date.AddDays(5), IsAvailable = true },
//                new ListingAvailability { Id = 2, ListingId = 2, Date = DateTime.UtcNow.Date.AddDays(10), IsAvailable = true }
//            );

//            // 13. Listing Amenities
//            modelBuilder.Entity<ListingAmenities>().HasData(
//                new ListingAmenities { Id = 1, ListingId = 1, AmenityId = 1 },
//                new ListingAmenities { Id = 2, ListingId = 1, AmenityId = 3 },
//                new ListingAmenities { Id = 3, ListingId = 2, AmenityId = 2 },
//                new ListingAmenities { Id = 4, ListingId = 2, AmenityId = 4 }
//            );

//            // 14. Bookings (future dates)
//            modelBuilder.Entity<Booking>().HasData(
//                new Booking
//                {
//                    Id = 1,
//                    ListingId = 1,
//                    UserId = 1,
//                    CheckInDate = DateTime.UtcNow.Date.AddDays(30),
//                    CheckOutDate = DateTime.UtcNow.Date.AddDays(35),
//                    TotalPrice = 2000m * 5,
//                    Status = BookingStatus.Confirmed
//                },
//                new Booking
//                {
//                    Id = 2,
//                    ListingId = 2,
//                    UserId = 2,
//                    CheckInDate = DateTime.UtcNow.Date.AddDays(45),
//                    CheckOutDate = DateTime.UtcNow.Date.AddDays(50),
//                    TotalPrice = 1500m * 5,
//                    Status = BookingStatus.Pending
//                }
//            );

//            // 15. Realtor Ratings
//            modelBuilder.Entity<RealtorRating>().HasData(
//                new RealtorRating { Id = 1, RealtorId = 1, Rating = 5, Comment = "Дуже професійно!" },
//                new RealtorRating { Id = 2, RealtorId = 2, Rating = 4, Comment = "Все було добре." }
//            );

//            // 16. Reviews
//            modelBuilder.Entity<Review>().HasData(
//                new Review { Id = 1, ListingId = 1, UserId = 1, Rating = 5, Comment = "Неймовірний відпочинок!" },
//                new Review { Id = 2, ListingId = 2, UserId = 2, Rating = 4, Comment = "Зручно та чисто." }
//            );
//        }
//    }
//}
