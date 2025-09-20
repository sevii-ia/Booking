using Microsoft.AspNetCore.Mvc;
using BookingApp.Interfaces;
using BookingApp.Models.ViewModels;
using BookingApp.Models.Entities;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using BookingApp.Models.Dtos;

using BookingApp.Models.Queries;


using Microsoft.AspNetCore.Authorization;


namespace BookingApp.Controllers
{
    public class ListingsController : Controller
    {
        private readonly IListingService _listingService;
        private readonly IFavoriteService _favoriteService;
        private readonly UserManager<ApplicationUser> _userManager;
        private readonly AppDbContext _context;

        public ListingsController(
            IListingService listingService,
            IFavoriteService favoriteService,
            UserManager<ApplicationUser> userManager,
            AppDbContext context)
        {
            _listingService = listingService;
            _favoriteService = favoriteService;
            _userManager = userManager;
            _context = context;

        }


        [HttpPost]
        public async Task<IActionResult> AddToFavorites([FromBody] FavoriteRequest request)
        {
            var user = await _userManager.GetUserAsync(User);
            if (user == null) return Unauthorized();

            await _favoriteService.AddToFavoritesAsync(user.Id, request.ListingId);
            return Json(new { success = true, action = "added" });
        }
     
        [HttpPost]
        public async Task<IActionResult> RemoveFromFavorites([FromBody] FavoriteRequest request)
        {
            var user = await _userManager.GetUserAsync(User);
            if (user == null) return Unauthorized();

            await _favoriteService.RemoveFromFavoritesAsync(user.Id, request.ListingId);
            return Json(new { success = true, action = "removed" });
        }

        public class FavoriteRequest
        {
            public int ListingId { get; set; }
        }
        //[HttpPost]
        //public async Task<IActionResult> CheckAvailability(int listingId, SearchAvailabilityDto dto)
        //{
        //    if (!ModelState.IsValid)
        //    {
        //        return Json(new { success = false, message = "Некоректні дані." });
        //    }

        //    var isAvailable = await _listingService.IsAvailableAsync(
        //        listingId,
        //        dto.CheckIn,
        //        dto.CheckOut,
        //        dto.Guests
        //    );

        //    return Json(new
        //    {
        //        success = true,
        //        available = isAvailable,
        //        message = isAvailable ? "Доступно для бронювання!" : "На вибрані дати немає місць."
        //    });
        //}

        [HttpGet]
        public async Task<IActionResult> Details(int id)
        {
            try
            {
                var listingDto = await _listingService.GetListingDetailsAsync(id);

                var user = await _userManager.GetUserAsync(User);
                bool isFavorite = false;

                if (user != null)
                {
                    isFavorite = await _favoriteService.IsFavoriteAsync(user.Id, id);
                }

                var viewModel = new ListingViewModel
                {
                    Id = listingDto.Id,
                    Title = listingDto.Title ?? string.Empty,
                    Description = listingDto.Description ?? string.Empty,
                    PricePerDay = listingDto.PricePerDay,
                    GuestsCount = listingDto.GuestsCount,
                    AllowsChildren = listingDto.AllowsChildren,
                    ProvidesCribs = listingDto.ProvidesCribs,
                    AllowsPets = listingDto.AllowsPets,
                    BathroomsCount = listingDto.BathroomsCount,
                    Size = listingDto.Size,
                    CheckInFrom = listingDto.CheckInFrom?.ToString(@"hh\:mm") ?? string.Empty,
                    CheckInTo = listingDto.CheckInTo?.ToString(@"hh\:mm") ?? string.Empty,
                    CheckOutFrom = listingDto.CheckOutFrom?.ToString(@"hh\:mm") ?? string.Empty,
                    CheckOutTo = listingDto.CheckOutTo?.ToString(@"hh\:mm") ?? string.Empty,
                    AcceptLongBookings = listingDto.AcceptLongBookings,
                    AvailableFrom = listingDto.AvailableFrom,
                    CityName = listingDto.CityName ?? string.Empty,
                    CountryName = listingDto.CountryName ?? string.Empty,
                    RegionName = listingDto.RegionName ?? string.Empty,
                    AddressStreet = listingDto.AddressStreet ?? string.Empty,
                    RealtorName = listingDto.RealtorName ?? string.Empty,
                    PhotoUrls = listingDto.PhotoUrls ?? new List<string>(),
                    AverageRating = listingDto.AverageRating,
                    Reviews = listingDto.Reviews?.Select(r => new ReviewViewModel
                    {
                        Id = r.Id,
                        Rating = r.Rating,
                        Comment = r.Comment ?? string.Empty,
                        ClientName = r.ClientName ?? string.Empty,
                        CreatedAt = r.CreatedAt
                    }).ToList() ?? new List<ReviewViewModel>(),
                    PropertyType = listingDto.PropertyType ?? string.Empty,
                    StayType = listingDto.StayType ?? string.Empty,
                    Category = listingDto.Category ?? string.Empty,
                    Amenities = listingDto.Amenities ?? new List<string>(),
                    Bedrooms = listingDto.Bedrooms?.Select(b => new BedroomViewModel
                    {
                        RoomType = b.RoomType ?? string.Empty,
                        BedsCount = b.BedsCount
                    }).ToList() ?? new List<BedroomViewModel>(),
                    IsFavorite = isFavorite
                };
                return View(viewModel);
            }
            catch (ArgumentException)
            {
                return NotFound();
            }
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> AddReview(int listingId, int rating, string comment)
        {
            var user = await _userManager.GetUserAsync(User);
            if (user == null)
            {
                return Unauthorized();
            }

            if (rating < 1 || rating > 10 || string.IsNullOrWhiteSpace(comment))
            {
                return BadRequest("Неправильні дані відгуку.");
            }

            var review = new Review
            {
                ListingId = listingId,
                ClientId = user.Id,
                Rating = rating,
                Comment = comment,
                CreatedAt = DateTime.UtcNow
            };

            _context.Reviews.Add(review);
            await _context.SaveChangesAsync();

            return RedirectToAction("Details", new { id = listingId });
        }
        [HttpGet]
        public async Task<IActionResult> SearchResults([FromQuery] ListingSearchQuery query)
        {
            ViewBag.MinPrice = await _listingService.GetMinPriceAsync();
            ViewBag.MaxPrice = await _listingService.GetMaxPriceAsync();
            ViewBag.Cities = await _listingService.GetAllCitiesAsync();
            ViewBag.Categories = await _listingService.GetListingCategoriesAsync();
            ViewBag.PropertyTypes = await _listingService.GetPropertyTypesAsync();
            ViewBag.Amenities = await _listingService.GetAmenitiesAsync();
            ViewBag.BedroomCounts = await _listingService.GetBedroomCountsAsync();
            ViewBag.BathroomCounts = await _listingService.GetBathroomCountsAsync();

            var listings = await _listingService.SearchListingsAsync(query);

            var user = await _userManager.GetUserAsync(User);
            HashSet<int> favoriteIds = new();
            if (user != null)
            {
                favoriteIds = (await _favoriteService.GetUserFavoritesAsync(user.Id)).ToHashSet();
            }

         //   var model = listings.Select(l => new ListingCardViewModel
         //   {
         //       Id = l.Id,
         //       Title = l.Title,
         //       PricePerDay = l.PricePerDay,
         //       City = l.Address?.City?.Name ?? "",
         //       Country = l.Address?.City?.Region?.Country?.Name ?? "",
         //       PhotoUrl = l.Photos.FirstOrDefault()?.Url ?? "/images/placeholder.jpg",
         //       AverageRating = l.Reviews.Any() ? Math.Round(l.Reviews.Average(r => (double)r.Rating), 2) : 0,
         //       ReviewCount = l.Reviews.Count,
         //       RatingLabel = l.Reviews.Any()
         //? (l.Reviews.Average(r => r.Rating) >= 9 ? "Чудово"
         //  : l.Reviews.Average(r => r.Rating) >= 8 ? "Дуже добре"
         //  : "Добре")
         //: "Без відгуків",
         //       IsFavorite = favoriteIds.Contains(l.Id)
         //   }).ToList();

            var model = listings.Select(l => new CardsViewModel
            {
                Id = l.Id,
                Title = l.Title,
                PricePerDay = l.PricePerDay,
                City = l.Address?.City?.Name ?? "",
                Country = l.Address?.City?.Region?.Country?.Name ?? "",
                PhotoUrl = l.Photos.FirstOrDefault()?.Url ?? "/images/placeholder.jpg",
                Rating = l.Reviews.Any() ? Math.Round(l.Reviews.Average(r => (double)r.Rating), 2) : 0,
                ReviewsCount = l.Reviews.Count,
                IsFavorite = favoriteIds.Contains(l.Id)
            }).ToList();

            return View(model);
        }

    }
}
