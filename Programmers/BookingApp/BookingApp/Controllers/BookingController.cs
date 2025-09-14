using BookingApp.Interfaces;
using BookingApp.Models.Entities;
using BookingApp.Models.ViewModels;
using BookingApp.Services;
using Microsoft.AspNetCore.Mvc;
using Newtonsoft.Json;

namespace BookingApp.Controllers
{
    public class BookingController : Controller
    {

        private readonly IRepository<Listing> _listingRepository;
        private readonly IListingService _listingService;
        public BookingController(IRepository<Listing> listingRepo, IListingService listingService)
        {
             _listingRepository = listingRepo;   
            _listingService = listingService;
        }
        public void SaveBookingToSession(BookingViewModel booking)
        {
            HttpContext.Session.SetString("BookingData", JsonConvert.SerializeObject(booking));
            DebugSession();
        }
        public BookingViewModel? GetBookingFromSession()
        {
            var json = HttpContext.Session.GetString("BookingData");
            return json == null ? null : JsonConvert.DeserializeObject<BookingViewModel>(json);
        }
        public void DebugSession()
        {
            var bookingJson = HttpContext.Session.GetString("BookingData");

            if (string.IsNullOrEmpty(bookingJson))
            {
                Console.WriteLine("Сесія пуста: BookingData не знайдено.");
                return;
            }

            try
            {
                var booking = JsonConvert.DeserializeObject<BookingViewModel>(bookingJson);
                Console.WriteLine("=== DEBUG SESSION ===");
                Console.WriteLine($"ListingId: {booking.ListingId}");
                Console.WriteLine($"CheckInDate: {booking.CheckInDate:yyyy-MM-dd}");
                Console.WriteLine($"CheckOutDate: {booking.CheckOutDate:yyyy-MM-dd}");
                Console.WriteLine($"GuestsCount: {booking.GuestsCount}");
                Console.WriteLine($"TotalPrice: {booking.TotalPrice}");
                Console.WriteLine($"Comment: {booking.Comment}");
                Console.WriteLine($"EstimatedArrivalTime: {booking.EstimatedArrivalTime}");
                Console.WriteLine("=====================");

            }
            catch (Exception ex)
            {
                Console.WriteLine("Помилка при десеріалізації BookingData: " + ex.Message);
            }
        }


        [HttpGet("booking/step1/{listingId}")]
        public async Task<IActionResult> Step1Async(int listingId)
        {
            var booking = GetBookingFromSession() ?? new BookingViewModel();
            booking.ListingId = listingId;

            var listingVm = await _listingService.GetListingForBookingAsync(listingId);
            ViewBag.Listing = listingVm;

            return View(booking);
        }
        [HttpPost]
        public async Task<IActionResult> Step1Async(BookingViewModel model)
        {
            if (!ModelState.IsValid)
            {
                var listingVm = await _listingService.GetListingForBookingAsync(model.ListingId);
                ViewBag.Listing = listingVm;
                return View(model);
            }

            var listing = await _listingService.GetListingForBookingAsync(model.ListingId);
            int nights = (model.CheckOutDate - model.CheckInDate).Days;
            model.TotalPrice = nights * listing.PricePerDay;

            SaveBookingToSession(model);

            return RedirectToAction("Step2", new { listingId = model.ListingId });
        }

        //[HttpGet("booking/step1/{listingId}")]
        //public async Task<IActionResult> Step1(int listingId)
        //{
        //    var listingVm = await _listingService.GetListingForBookingAsync(listingId);
        //    if (listingVm == null) return NotFound();

        //    var bookingVm = new BookingStep1ViewModel
        //    {
        //        ListingId = listingVm.Id,
        //        CheckInDate = DateTime.Today,
        //        CheckOutDate = DateTime.Today.AddDays(1),
        //        GuestsCount = 1,
        //        PricePerDay = listingVm.PricePerDay,
        //        MaxGuests = listingVm.GuestsCount
        //    };

        //    ViewBag.Listing = listingVm;

        //    return View(bookingVm);
        //}

        //[HttpPost]
        //public async Task<IActionResult> Step1(BookingStep1ViewModel model)
        //{
        //    var listing = (await _listingRepository.GetAsync(
        //        l => l.Id == model.ListingId,
        //        includeProperties: "PropertyType,Address,Address.City,Address.City.Region,Address.City.Region.Country,Photos"
        //    )).FirstOrDefault();
        //    if (listing == null) return NotFound();

        //    if (!ModelState.IsValid)
        //    {
        //        ViewBag.Listing = listing;
        //        return View(model);
        //    }

        //    var nights = (model.CheckOutDate - model.CheckInDate).Days;
        //    var total = listing.PricePerDay * nights;

        //    var bookingData = new Booking
        //    {
        //        ListingId = listing.Id,
        //        CheckInDate = model.CheckInDate,
        //        CheckOutDate = model.CheckOutDate,
        //        GuestsCount = model.GuestsCount,
        //        TotalPrice = total
        //    };

        //    HttpContext.Session.SetString("BookingData", JsonConvert.SerializeObject(bookingData));
        //    DebugSession();
        //    return RedirectToAction("Step2", new { listingId = listing.Id });
        //}

    }
}
