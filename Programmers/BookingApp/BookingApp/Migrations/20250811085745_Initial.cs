using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace BookingApp.Migrations
{
    /// <inheritdoc />
    public partial class Initial : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.InsertData(
                table: "Amenities",
                columns: new[] { "Id", "Name" },
                values: new object[,]
                {
                    { 1, "Кондиціонер" },
                    { 2, "Опалення" },
                    { 3, "Безкоштовний Wi-Fi" },
                    { 4, "Кухня" },
                    { 5, "Пральна машина" },
                    { 6, "Телевізор" },
                    { 7, "Сніданок включено" },
                    { 8, "Парковка для гостей" }
                });

            migrationBuilder.InsertData(
                table: "AspNetUsers",
                columns: new[] { "Id", "AccessFailedCount", "Birthday", "Citizenship", "ConcurrencyStamp", "CreatedAt", "Email", "EmailConfirmed", "FirstName", "IsBlocked", "LastName", "LockoutEnabled", "LockoutEnd", "NormalizedEmail", "NormalizedUserName", "OwnerType", "PasswordHash", "PhoneNumber", "PhoneNumberConfirmed", "SecurityStamp", "Sex", "TwoFactorEnabled", "UserName", "UserPhotoUrl" },
                values: new object[,]
                {
                    { 1, 0, new DateTime(1985, 3, 12, 0, 0, 0, 0, DateTimeKind.Unspecified), "Україна", "5fa20159-2e0e-4861-8f28-26c5ff83ecc7", new DateTime(2025, 8, 11, 0, 0, 0, 0, DateTimeKind.Unspecified), "realtor.lviv@example.com", true, "Іван", false, "Львівський", false, null, null, null, null, null, "+380501112233", false, null, "Чоловік", false, "realtor_lviv", null },
                    { 2, 0, new DateTime(1990, 7, 22, 0, 0, 0, 0, DateTimeKind.Unspecified), "Україна", "d5514a34-cb2f-4ae3-810c-6ec502de7c9c", new DateTime(2025, 8, 11, 0, 0, 0, 0, DateTimeKind.Unspecified), "realtor.kyiv@example.com", true, "Олена", false, "Київська", false, null, null, null, null, null, "+380672223344", false, null, "Жінка", false, "realtor_kyiv", null },
                    { 3, 0, new DateTime(1995, 11, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Україна", "1d50e3f1-7b51-4b6d-94b5-6d957a7ce6c4", new DateTime(2025, 8, 11, 0, 0, 0, 0, DateTimeKind.Unspecified), "client1@example.com", true, "Петро", false, "Клієнт", false, null, null, null, null, null, "+380931112233", false, null, "Чоловік", false, "client1", null },
                    { 4, 0, new DateTime(1993, 5, 15, 0, 0, 0, 0, DateTimeKind.Unspecified), "Україна", "ac19ebb6-1091-40cd-ab9f-99a429718198", new DateTime(2025, 8, 11, 0, 0, 0, 0, DateTimeKind.Unspecified), "client2@example.com", true, "Анна", false, "Клієнтка", false, null, null, null, null, null, "+380991234567", false, null, "Жінка", false, "client2", null }
                });

            migrationBuilder.InsertData(
                table: "Country",
                columns: new[] { "Id", "Name" },
                values: new object[] { 1, "Україна" });

            migrationBuilder.InsertData(
                table: "PropertyTypes",
                columns: new[] { "Id", "Description", "Name" },
                values: new object[,]
                {
                    { 1, "Окрема будівля", "Будинок" },
                    { 2, "Квартира в будинку", "Апартаменти" },
                    { 3, "Готельний номер", "Готель" },
                    { 4, "Хостел", "Хостел" }
                });

            migrationBuilder.InsertData(
                table: "StayTypes",
                columns: new[] { "Id", "Name" },
                values: new object[,]
                {
                    { 1, "Помешкання повністю" },
                    { 2, "Приватна кімната" },
                    { 3, "Спільна кімната" },
                    { 4, "Кімната в готелі" }
                });

            migrationBuilder.InsertData(
                table: "listingCategories",
                columns: new[] { "Id", "Description", "Name" },
                values: new object[,]
                {
                    { 1, "Розкішна окрема будівля", "Вілла" },
                    { 2, "Гірський будинок", "Шале" },
                    { 3, "Готель для відпочинку", "Курортний готель" }
                });

            migrationBuilder.InsertData(
                table: "RealtorRatings",
                columns: new[] { "Id", "ClientId", "Comment", "CreatedAt", "Rating", "RealtorId" },
                values: new object[,]
                {
                    { 1, 3, "Дуже професійно!", new DateTime(2025, 8, 11, 0, 0, 0, 0, DateTimeKind.Unspecified), 5, 1 },
                    { 2, 4, "Все було добре.", new DateTime(2025, 8, 11, 0, 0, 0, 0, DateTimeKind.Unspecified), 4, 2 }
                });

            migrationBuilder.InsertData(
                table: "Regions",
                columns: new[] { "Id", "CountryId", "Name" },
                values: new object[,]
                {
                    { 1, 1, "Львівська обл" },
                    { 2, 1, "Івано-Франківська обл" },
                    { 3, 1, "Київська обл" }
                });

            migrationBuilder.InsertData(
                table: "Cities",
                columns: new[] { "Id", "Latitude", "Longitude", "Name", "RegionId" },
                values: new object[,]
                {
                    { 1, 49.839700000000001, 24.029699999999998, "Львів", 1 },
                    { 2, 49.352800000000002, 23.501200000000001, "Дрогобич", 1 },
                    { 3, 48.921500000000002, 24.709700000000002, "Івано-Франківськ", 2 },
                    { 4, 48.533700000000003, 25.0334, "Коломия", 2 },
                    { 5, 50.450099999999999, 30.523399999999999, "Київ", 3 },
                    { 6, 49.796500000000002, 30.115600000000001, "Біла Церква", 3 }
                });

            migrationBuilder.InsertData(
                table: "Addresses",
                columns: new[] { "Id", "ApartmentInfo", "CityId", "Latitude", "Longitude", "Name", "Street", "ZipCode" },
                values: new object[,]
                {
                    { 1, "1 поверх", 1, 49.8419f, 24.0315f, "Площа Ринок, 1", "Площа Ринок", "79000" },
                    { 2, "3 поверх", 1, 49.8413f, 24.0307f, "вул. Валова, 10", "Валова", "79000" },
                    { 3, "2 поверх", 1, 49.8431f, 24.0284f, "вул. Друкарська, 7", "Друкарська", "79000" },
                    { 4, "4 поверх", 3, 48.922f, 24.71f, "вул. Незалежності, 15", "Незалежності", "76000" },
                    { 5, "1 поверх", 3, 48.9235f, 24.7087f, "вул. Мазепи, 22", "Мазепи", "76000" },
                    { 6, "5 поверх", 5, 50.4477f, 30.5196f, "Хрещатик, 22", "Хрещатик", "01001" },
                    { 7, "10 поверх", 5, 50.449f, 30.5169f, "вул. Сагайдачного, 10", "Сагайдачного", "01002" }
                });

            migrationBuilder.InsertData(
                table: "CityPhotos",
                columns: new[] { "Id", "CityId", "Url" },
                values: new object[,]
                {
                    { 1, 1, "images/ui/images/cities/lviv.jpg" },
                    { 2, 2, "images/ui/images/cities/drohobych.jpg" },
                    { 3, 3, "images/ui/images/cities/ivano-frankivsk.jpg" },
                    { 4, 4, "images/ui/images/cities/kolomyia.jpg" },
                    { 5, 5, "images/ui/images/cities/kyiv.jpg" },
                    { 6, 6, "images/ui/images/cities/bila-tserkva.jpg" }
                });

            migrationBuilder.InsertData(
                table: "Listings",
                columns: new[] { "Id", "AcceptLongBookings", "AddressId", "AllowsChildren", "AllowsPets", "ApplicationUserId", "AvailableFrom", "BathroomsCount", "CategoryId", "CheckInFrom", "CheckInTo", "CheckOutFrom", "CheckOutTo", "CityId", "CityId1", "CreatedAt", "Description", "GuestsCount", "IsActive", "Latitude", "Longitude", "PricePerDay", "PropertyTypeId", "ProvidesCribs", "RealtorId", "Size", "StayTypeId", "Title" },
                values: new object[,]
                {
                    { 1, true, 1, true, false, null, new DateTime(2025, 8, 17, 0, 0, 0, 0, DateTimeKind.Unspecified), 1, 3, new TimeSpan(0, 14, 0, 0, 0), new TimeSpan(0, 22, 0, 0, 0), new TimeSpan(0, 7, 0, 0, 0), new TimeSpan(0, 11, 0, 0, 0), 1, null, new DateTime(2025, 8, 11, 0, 0, 0, 0, DateTimeKind.Unspecified), "Комфортний готель у центрі Львова", 2, true, 49.841900000000003, 24.031500000000001, 1200m, 3, true, 1, 40f, 4, "Готель Львівський" },
                    { 2, false, 2, true, true, null, new DateTime(2025, 8, 17, 0, 0, 0, 0, DateTimeKind.Unspecified), 2, 1, new TimeSpan(0, 15, 0, 0, 0), new TimeSpan(0, 21, 0, 0, 0), new TimeSpan(0, 7, 0, 0, 0), new TimeSpan(0, 11, 0, 0, 0), 1, null, new DateTime(2025, 8, 11, 0, 0, 0, 0, DateTimeKind.Unspecified), "Затишні апартаменти з усіма зручностями", 4, true, 49.841299999999997, 24.0307, 1800m, 2, false, 1, 55f, 1, "Апартаменти на Валова" },
                    { 3, true, 3, true, true, null, new DateTime(2025, 8, 17, 0, 0, 0, 0, DateTimeKind.Unspecified), 3, 1, new TimeSpan(0, 13, 0, 0, 0), new TimeSpan(0, 20, 0, 0, 0), new TimeSpan(0, 8, 0, 0, 0), new TimeSpan(0, 12, 0, 0, 0), 1, null, new DateTime(2025, 8, 11, 0, 0, 0, 0, DateTimeKind.Unspecified), "Простора вілла з приватним двором", 8, true, 49.8431, 24.028400000000001, 4000m, 1, true, 1, 120f, 1, "Вілла біля Площі Ринок" },
                    { 4, false, 4, true, false, null, new DateTime(2025, 8, 17, 0, 0, 0, 0, DateTimeKind.Unspecified), 1, 3, new TimeSpan(0, 14, 0, 0, 0), new TimeSpan(0, 22, 0, 0, 0), new TimeSpan(0, 7, 0, 0, 0), new TimeSpan(0, 11, 0, 0, 0), 3, null, new DateTime(2025, 8, 11, 0, 0, 0, 0, DateTimeKind.Unspecified), "Зручний готель біля центру міста", 2, true, 48.921999999999997, 24.710000000000001, 900m, 3, false, 2, 35f, 4, "Готель Івано-Франківськ" },
                    { 5, true, 5, true, true, null, new DateTime(2025, 8, 17, 0, 0, 0, 0, DateTimeKind.Unspecified), 1, 2, new TimeSpan(0, 15, 0, 0, 0), new TimeSpan(0, 21, 0, 0, 0), new TimeSpan(0, 7, 0, 0, 0), new TimeSpan(0, 11, 0, 0, 0), 3, null, new DateTime(2025, 8, 11, 0, 0, 0, 0, DateTimeKind.Unspecified), "Сучасні апартаменти з видом на парк", 3, true, 48.923499999999997, 24.7087, 1200m, 2, false, 2, 50f, 1, "Апартаменти на Незалежності" },
                    { 6, false, 6, true, false, null, new DateTime(2025, 8, 17, 0, 0, 0, 0, DateTimeKind.Unspecified), 1, 3, new TimeSpan(0, 14, 0, 0, 0), new TimeSpan(0, 23, 0, 0, 0), new TimeSpan(0, 7, 0, 0, 0), new TimeSpan(0, 11, 0, 0, 0), 5, null, new DateTime(2025, 8, 11, 0, 0, 0, 0, DateTimeKind.Unspecified), "Стильний готель у центрі Києва", 2, true, 50.447699999999998, 30.519600000000001, 2200m, 3, true, 2, 45f, 4, "Готель Київ Плаза" },
                    { 7, true, 7, true, true, null, new DateTime(2025, 8, 17, 0, 0, 0, 0, DateTimeKind.Unspecified), 2, 1, new TimeSpan(0, 15, 0, 0, 0), new TimeSpan(0, 22, 0, 0, 0), new TimeSpan(0, 7, 0, 0, 0), new TimeSpan(0, 11, 0, 0, 0), 5, null, new DateTime(2025, 8, 11, 0, 0, 0, 0, DateTimeKind.Unspecified), "Затишні апартаменти в центрі Києва", 4, true, 50.448999999999998, 30.5169, 1800m, 2, false, 2, 60f, 1, "Апартаменти на Сагайдачного" }
                });

            migrationBuilder.InsertData(
                table: "Bookings",
                columns: new[] { "Id", "ApplicationUserId", "CheckInDate", "CheckOutDate", "ClientId", "CreatedAt", "ListingId", "Status" },
                values: new object[,]
                {
                    { 1, null, new TimeSpan(0, 0, 0, 14, 0), new TimeSpan(0, 0, 0, 11, 0), 3, new DateTime(2025, 8, 11, 0, 0, 0, 0, DateTimeKind.Unspecified), 1, 1 },
                    { 2, null, new TimeSpan(0, 0, 0, 14, 0), new TimeSpan(0, 0, 0, 11, 0), 4, new DateTime(2025, 8, 11, 0, 0, 0, 0, DateTimeKind.Unspecified), 2, 0 }
                });

            migrationBuilder.InsertData(
                table: "ListingAmenities",
                columns: new[] { "Id", "AmenitiesId", "ListingId" },
                values: new object[,]
                {
                    { 1, 1, 1 },
                    { 2, 3, 1 },
                    { 3, 2, 2 },
                    { 4, 4, 2 },
                    { 5, 5, 3 },
                    { 6, 6, 3 },
                    { 7, 1, 4 },
                    { 8, 3, 5 },
                    { 9, 2, 6 },
                    { 10, 4, 7 }
                });

            migrationBuilder.InsertData(
                table: "ListingAvailability",
                columns: new[] { "Id", "AvailableFrom", "AvailableTo", "ListingId" },
                values: new object[,]
                {
                    { 1, new DateTime(2025, 8, 12, 0, 0, 0, 0, DateTimeKind.Unspecified), new DateTime(2026, 8, 11, 0, 0, 0, 0, DateTimeKind.Unspecified), 1 },
                    { 2, new DateTime(2025, 8, 16, 0, 0, 0, 0, DateTimeKind.Unspecified), new DateTime(2026, 8, 11, 0, 0, 0, 0, DateTimeKind.Unspecified), 2 },
                    { 3, new DateTime(2025, 8, 21, 0, 0, 0, 0, DateTimeKind.Unspecified), new DateTime(2026, 8, 11, 0, 0, 0, 0, DateTimeKind.Unspecified), 3 },
                    { 4, new DateTime(2025, 8, 14, 0, 0, 0, 0, DateTimeKind.Unspecified), new DateTime(2026, 8, 11, 0, 0, 0, 0, DateTimeKind.Unspecified), 4 },
                    { 5, new DateTime(2025, 8, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), new DateTime(2026, 8, 11, 0, 0, 0, 0, DateTimeKind.Unspecified), 5 },
                    { 6, new DateTime(2025, 8, 13, 0, 0, 0, 0, DateTimeKind.Unspecified), new DateTime(2026, 8, 11, 0, 0, 0, 0, DateTimeKind.Unspecified), 6 },
                    { 7, new DateTime(2025, 8, 17, 0, 0, 0, 0, DateTimeKind.Unspecified), new DateTime(2026, 8, 11, 0, 0, 0, 0, DateTimeKind.Unspecified), 7 }
                });

            migrationBuilder.InsertData(
                table: "ListingPhotos",
                columns: new[] { "Id", "ListingId", "Url" },
                values: new object[,]
                {
                    { 1, 1, "images/listings/lviv-hotel.jpg" },
                    { 2, 2, "images/listings/lviv-apartment.jpg" },
                    { 3, 3, "images/listings/lviv-villa.jpg" },
                    { 4, 4, "images/listings/if-hotel.jpg" },
                    { 5, 5, "images/listings/if-apartment.jpg" },
                    { 6, 6, "images/listings/kyiv-hotel.jpg" },
                    { 7, 7, "images/listings/kyiv-apartment.jpg" }
                });

            migrationBuilder.InsertData(
                table: "Reviews",
                columns: new[] { "Id", "ClientId", "Comment", "CreatedAt", "ListingId", "Rating" },
                values: new object[,]
                {
                    { 1, 3, "Неймовірний відпочинок!", new DateTime(2025, 8, 11, 0, 0, 0, 0, DateTimeKind.Unspecified), 1, 5 },
                    { 2, 4, "Зручно та чисто.", new DateTime(2025, 8, 11, 0, 0, 0, 0, DateTimeKind.Unspecified), 2, 4 }
                });

            migrationBuilder.InsertData(
                table: "listingBedrooms",
                columns: new[] { "Id", "BedsCount", "ListingId", "RoomType" },
                values: new object[,]
                {
                    { 1, 1, 1, "Вітальня" },
                    { 2, 1, 1, "Спальня" },
                    { 3, 2, 2, "Спальня" },
                    { 4, 3, 3, "Спальня" },
                    { 5, 1, 3, "Вітальня" },
                    { 6, 1, 4, "Спальня" },
                    { 7, 2, 5, "Спальня" },
                    { 8, 1, 6, "Вітальня" },
                    { 9, 2, 7, "Спальня" }
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "Amenities",
                keyColumn: "Id",
                keyValue: 7);

            migrationBuilder.DeleteData(
                table: "Amenities",
                keyColumn: "Id",
                keyValue: 8);

            migrationBuilder.DeleteData(
                table: "Bookings",
                keyColumn: "Id",
                keyValue: 1);

            migrationBuilder.DeleteData(
                table: "Bookings",
                keyColumn: "Id",
                keyValue: 2);

            migrationBuilder.DeleteData(
                table: "CityPhotos",
                keyColumn: "Id",
                keyValue: 1);

            migrationBuilder.DeleteData(
                table: "CityPhotos",
                keyColumn: "Id",
                keyValue: 2);

            migrationBuilder.DeleteData(
                table: "CityPhotos",
                keyColumn: "Id",
                keyValue: 3);

            migrationBuilder.DeleteData(
                table: "CityPhotos",
                keyColumn: "Id",
                keyValue: 4);

            migrationBuilder.DeleteData(
                table: "CityPhotos",
                keyColumn: "Id",
                keyValue: 5);

            migrationBuilder.DeleteData(
                table: "CityPhotos",
                keyColumn: "Id",
                keyValue: 6);

            migrationBuilder.DeleteData(
                table: "ListingAmenities",
                keyColumn: "Id",
                keyValue: 1);

            migrationBuilder.DeleteData(
                table: "ListingAmenities",
                keyColumn: "Id",
                keyValue: 2);

            migrationBuilder.DeleteData(
                table: "ListingAmenities",
                keyColumn: "Id",
                keyValue: 3);

            migrationBuilder.DeleteData(
                table: "ListingAmenities",
                keyColumn: "Id",
                keyValue: 4);

            migrationBuilder.DeleteData(
                table: "ListingAmenities",
                keyColumn: "Id",
                keyValue: 5);

            migrationBuilder.DeleteData(
                table: "ListingAmenities",
                keyColumn: "Id",
                keyValue: 6);

            migrationBuilder.DeleteData(
                table: "ListingAmenities",
                keyColumn: "Id",
                keyValue: 7);

            migrationBuilder.DeleteData(
                table: "ListingAmenities",
                keyColumn: "Id",
                keyValue: 8);

            migrationBuilder.DeleteData(
                table: "ListingAmenities",
                keyColumn: "Id",
                keyValue: 9);

            migrationBuilder.DeleteData(
                table: "ListingAmenities",
                keyColumn: "Id",
                keyValue: 10);

            migrationBuilder.DeleteData(
                table: "ListingAvailability",
                keyColumn: "Id",
                keyValue: 1);

            migrationBuilder.DeleteData(
                table: "ListingAvailability",
                keyColumn: "Id",
                keyValue: 2);

            migrationBuilder.DeleteData(
                table: "ListingAvailability",
                keyColumn: "Id",
                keyValue: 3);

            migrationBuilder.DeleteData(
                table: "ListingAvailability",
                keyColumn: "Id",
                keyValue: 4);

            migrationBuilder.DeleteData(
                table: "ListingAvailability",
                keyColumn: "Id",
                keyValue: 5);

            migrationBuilder.DeleteData(
                table: "ListingAvailability",
                keyColumn: "Id",
                keyValue: 6);

            migrationBuilder.DeleteData(
                table: "ListingAvailability",
                keyColumn: "Id",
                keyValue: 7);

            migrationBuilder.DeleteData(
                table: "ListingPhotos",
                keyColumn: "Id",
                keyValue: 1);

            migrationBuilder.DeleteData(
                table: "ListingPhotos",
                keyColumn: "Id",
                keyValue: 2);

            migrationBuilder.DeleteData(
                table: "ListingPhotos",
                keyColumn: "Id",
                keyValue: 3);

            migrationBuilder.DeleteData(
                table: "ListingPhotos",
                keyColumn: "Id",
                keyValue: 4);

            migrationBuilder.DeleteData(
                table: "ListingPhotos",
                keyColumn: "Id",
                keyValue: 5);

            migrationBuilder.DeleteData(
                table: "ListingPhotos",
                keyColumn: "Id",
                keyValue: 6);

            migrationBuilder.DeleteData(
                table: "ListingPhotos",
                keyColumn: "Id",
                keyValue: 7);

            migrationBuilder.DeleteData(
                table: "PropertyTypes",
                keyColumn: "Id",
                keyValue: 4);

            migrationBuilder.DeleteData(
                table: "RealtorRatings",
                keyColumn: "Id",
                keyValue: 1);

            migrationBuilder.DeleteData(
                table: "RealtorRatings",
                keyColumn: "Id",
                keyValue: 2);

            migrationBuilder.DeleteData(
                table: "Reviews",
                keyColumn: "Id",
                keyValue: 1);

            migrationBuilder.DeleteData(
                table: "Reviews",
                keyColumn: "Id",
                keyValue: 2);

            migrationBuilder.DeleteData(
                table: "StayTypes",
                keyColumn: "Id",
                keyValue: 2);

            migrationBuilder.DeleteData(
                table: "StayTypes",
                keyColumn: "Id",
                keyValue: 3);

            migrationBuilder.DeleteData(
                table: "listingBedrooms",
                keyColumn: "Id",
                keyValue: 1);

            migrationBuilder.DeleteData(
                table: "listingBedrooms",
                keyColumn: "Id",
                keyValue: 2);

            migrationBuilder.DeleteData(
                table: "listingBedrooms",
                keyColumn: "Id",
                keyValue: 3);

            migrationBuilder.DeleteData(
                table: "listingBedrooms",
                keyColumn: "Id",
                keyValue: 4);

            migrationBuilder.DeleteData(
                table: "listingBedrooms",
                keyColumn: "Id",
                keyValue: 5);

            migrationBuilder.DeleteData(
                table: "listingBedrooms",
                keyColumn: "Id",
                keyValue: 6);

            migrationBuilder.DeleteData(
                table: "listingBedrooms",
                keyColumn: "Id",
                keyValue: 7);

            migrationBuilder.DeleteData(
                table: "listingBedrooms",
                keyColumn: "Id",
                keyValue: 8);

            migrationBuilder.DeleteData(
                table: "listingBedrooms",
                keyColumn: "Id",
                keyValue: 9);

            migrationBuilder.DeleteData(
                table: "Amenities",
                keyColumn: "Id",
                keyValue: 1);

            migrationBuilder.DeleteData(
                table: "Amenities",
                keyColumn: "Id",
                keyValue: 2);

            migrationBuilder.DeleteData(
                table: "Amenities",
                keyColumn: "Id",
                keyValue: 3);

            migrationBuilder.DeleteData(
                table: "Amenities",
                keyColumn: "Id",
                keyValue: 4);

            migrationBuilder.DeleteData(
                table: "Amenities",
                keyColumn: "Id",
                keyValue: 5);

            migrationBuilder.DeleteData(
                table: "Amenities",
                keyColumn: "Id",
                keyValue: 6);

            migrationBuilder.DeleteData(
                table: "AspNetUsers",
                keyColumn: "Id",
                keyValue: 3);

            migrationBuilder.DeleteData(
                table: "AspNetUsers",
                keyColumn: "Id",
                keyValue: 4);

            migrationBuilder.DeleteData(
                table: "Cities",
                keyColumn: "Id",
                keyValue: 2);

            migrationBuilder.DeleteData(
                table: "Cities",
                keyColumn: "Id",
                keyValue: 4);

            migrationBuilder.DeleteData(
                table: "Cities",
                keyColumn: "Id",
                keyValue: 6);

            migrationBuilder.DeleteData(
                table: "Listings",
                keyColumn: "Id",
                keyValue: 1);

            migrationBuilder.DeleteData(
                table: "Listings",
                keyColumn: "Id",
                keyValue: 2);

            migrationBuilder.DeleteData(
                table: "Listings",
                keyColumn: "Id",
                keyValue: 3);

            migrationBuilder.DeleteData(
                table: "Listings",
                keyColumn: "Id",
                keyValue: 4);

            migrationBuilder.DeleteData(
                table: "Listings",
                keyColumn: "Id",
                keyValue: 5);

            migrationBuilder.DeleteData(
                table: "Listings",
                keyColumn: "Id",
                keyValue: 6);

            migrationBuilder.DeleteData(
                table: "Listings",
                keyColumn: "Id",
                keyValue: 7);

            migrationBuilder.DeleteData(
                table: "Addresses",
                keyColumn: "Id",
                keyValue: 1);

            migrationBuilder.DeleteData(
                table: "Addresses",
                keyColumn: "Id",
                keyValue: 2);

            migrationBuilder.DeleteData(
                table: "Addresses",
                keyColumn: "Id",
                keyValue: 3);

            migrationBuilder.DeleteData(
                table: "Addresses",
                keyColumn: "Id",
                keyValue: 4);

            migrationBuilder.DeleteData(
                table: "Addresses",
                keyColumn: "Id",
                keyValue: 5);

            migrationBuilder.DeleteData(
                table: "Addresses",
                keyColumn: "Id",
                keyValue: 6);

            migrationBuilder.DeleteData(
                table: "Addresses",
                keyColumn: "Id",
                keyValue: 7);

            migrationBuilder.DeleteData(
                table: "AspNetUsers",
                keyColumn: "Id",
                keyValue: 1);

            migrationBuilder.DeleteData(
                table: "AspNetUsers",
                keyColumn: "Id",
                keyValue: 2);

            migrationBuilder.DeleteData(
                table: "PropertyTypes",
                keyColumn: "Id",
                keyValue: 1);

            migrationBuilder.DeleteData(
                table: "PropertyTypes",
                keyColumn: "Id",
                keyValue: 2);

            migrationBuilder.DeleteData(
                table: "PropertyTypes",
                keyColumn: "Id",
                keyValue: 3);

            migrationBuilder.DeleteData(
                table: "StayTypes",
                keyColumn: "Id",
                keyValue: 1);

            migrationBuilder.DeleteData(
                table: "StayTypes",
                keyColumn: "Id",
                keyValue: 4);

            migrationBuilder.DeleteData(
                table: "listingCategories",
                keyColumn: "Id",
                keyValue: 1);

            migrationBuilder.DeleteData(
                table: "listingCategories",
                keyColumn: "Id",
                keyValue: 2);

            migrationBuilder.DeleteData(
                table: "listingCategories",
                keyColumn: "Id",
                keyValue: 3);

            migrationBuilder.DeleteData(
                table: "Cities",
                keyColumn: "Id",
                keyValue: 1);

            migrationBuilder.DeleteData(
                table: "Cities",
                keyColumn: "Id",
                keyValue: 3);

            migrationBuilder.DeleteData(
                table: "Cities",
                keyColumn: "Id",
                keyValue: 5);

            migrationBuilder.DeleteData(
                table: "Regions",
                keyColumn: "Id",
                keyValue: 1);

            migrationBuilder.DeleteData(
                table: "Regions",
                keyColumn: "Id",
                keyValue: 2);

            migrationBuilder.DeleteData(
                table: "Regions",
                keyColumn: "Id",
                keyValue: 3);

            migrationBuilder.DeleteData(
                table: "Country",
                keyColumn: "Id",
                keyValue: 1);
        }
    }
}
