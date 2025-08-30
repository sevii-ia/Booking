using Microsoft.AspNetCore.Mvc;
using BookingApp.Interfaces;
using BookingApp.Models.ViewModels;

namespace BookingApp.Controllers
{
    public class ListingsController : Controller
    {
        private readonly IListingService _listingService;

        public ListingsController(IListingService listingService)
        {
            _listingService = listingService;
        }

        [HttpGet]
        public async Task<IActionResult> Details(int id)
        {
            try
            {
                var listingDto = await _listingService.GetListingDetailsAsync(id);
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
                    }).ToList() ?? new List<BedroomViewModel>()
                };
                return View(viewModel);
            }
            catch (ArgumentException)
            {
                return NotFound();
            }
        }
    }
}