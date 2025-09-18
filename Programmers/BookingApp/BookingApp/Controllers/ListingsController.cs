using Microsoft.AspNetCore.Mvc;
using BookingApp.Interfaces;
using BookingApp.Models.ViewModels;
using BookingApp.Models.Entities;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using BookingApp.Models.Dtos;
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
    }
}