using BookingApp.Models.Entities;
using BookingApp.Models.ViewModels;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace BookingApp.Controllers
{
    public class BookingController : Controller
    {
        private readonly AppDbContext _context;

        public BookingController(AppDbContext context)
        {
            _context = context;
        }


        public IActionResult Create(int listingId)
        {
            var listing = _context.Listings
                .Include(l => l.Photos)
                .FirstOrDefault(l => l.Id == listingId);

            if (listing == null) return NotFound();

            var booking = new Booking
            {
                ListingId = listingId,
                CheckInDate = DateTime.Today.AddHours(14),
                CheckOutDate = DateTime.Today.AddDays(2).AddHours(12)
            };

            var viewModel = new CreateBookingViewModel
            {
                ListingId = listingId,
                Listing = listing,
                Booking = booking,
              
            };

            return View(viewModel);
        }


        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(CreateBookingViewModel model)
        {
            if (!ModelState.IsValid)
            {
                var errors = ModelState.Values.SelectMany(v => v.Errors)
                                              .Select(e => e.ErrorMessage);
                Console.WriteLine("Validation failed: " + string.Join(", ", errors));
                return View(model);
            }


            var booking = new Booking
            {
                ListingId = model.ListingId,
                CheckInDate = model.Booking.CheckInDate,
                CheckOutDate = model.Booking.CheckOutDate,
                ArrivalTime = model.Booking.ArrivalTime,
                SpecialRequests = model.Booking.SpecialRequests,
                CreatedAt = DateTime.UtcNow,
                ClientId = 1 
            };

            _context.Add(booking);
            await _context.SaveChangesAsync();

          
            return RedirectToAction("GuestDetails", new { id = booking.Id });
        }
        public async Task<IActionResult> CreateBookingRedirect(int listingId)
{
    var listing = await _context.Listings.FindAsync(listingId);
    if (listing == null) return NotFound();

    var booking = new Booking
    {
        ListingId = listingId,
        CheckInDate = DateTime.Today.AddHours(14),
        CheckOutDate = DateTime.Today.AddDays(2).AddHours(12),
        CreatedAt = DateTime.UtcNow,
        ClientId = 1 
    };

    _context.Bookings.Add(booking);
    await _context.SaveChangesAsync();

    return RedirectToAction("GuestDetails", new { id = booking.Id });
}


        public async Task<IActionResult> GuestDetails(int id)
        {
            var booking = await _context.Bookings
                .Include(b => b.Listing)
                .FirstOrDefaultAsync(b => b.Id == id);

            if (booking == null) return NotFound();

            var vm = new GuestDetailsViewModel
            {
                BookingId = booking.Id,
                ListingId = booking.ListingId,
                CheckInDate = booking.CheckInDate,
                CheckOutDate = booking.CheckOutDate,
                PricePerNight = booking.Listing.PricePerDay,
                BasePrice = booking.Listing.PricePerDay * (decimal)(booking.CheckOutDate - booking.CheckInDate).TotalDays,
                Discount = (booking.Listing.PricePerDay * (decimal)(booking.CheckOutDate - booking.CheckInDate).TotalDays) * 0.10m,
                Total = (booking.Listing.PricePerDay * (decimal)(booking.CheckOutDate - booking.CheckInDate).TotalDays) * 0.90m,

                FirstName = booking.FirstName,
                LastName = booking.LastName,
                Email = booking.Email,
                PhoneNumber = booking.PhoneNumber,
                SpecialRequests = booking.SpecialRequests,
                ArrivalTime = booking.ArrivalTime
            };


            return View(vm);
        }

 
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> GuestDetails(GuestDetailsViewModel model)
        {
            if (!ModelState.IsValid)
            {
                return View(model);
            }

            var booking = await _context.Bookings.FindAsync(model.BookingId);
            if (booking == null) return NotFound();

            booking.FirstName = model.FirstName;
            booking.LastName = model.LastName;
            booking.Email = model.Email;
            booking.PhoneNumber = model.PhoneNumber;
            booking.ArrivalTime = model.ArrivalTime;
            booking.SpecialRequests = model.SpecialRequests;

            await _context.SaveChangesAsync();

            return RedirectToAction("Confirmation", new { id = booking.Id });
        }



        public async Task<IActionResult> Confirmation(int id)
        {
            var booking = await _context.Bookings
                .Include(b => b.Listing)
                .FirstOrDefaultAsync(b => b.Id == id);

            if (booking == null) return NotFound();

            var vm = new ConfirmationViewModel
            {
                BookingId = booking.Id,
                ListingTitle = booking.Listing.Title,
                CheckInDate = booking.CheckInDate,
                CheckOutDate = booking.CheckOutDate,
                Total = (booking.Listing.PricePerDay * (decimal)(booking.CheckOutDate - booking.CheckInDate).TotalDays) * 0.90m,

                FirstName = booking.FirstName,
                LastName = booking.LastName,
                Email = booking.Email,
                PhoneNumber = booking.PhoneNumber,

                CardLast4 = "**** 1234",
                PaymentMethod = "Visa"
            };

            return View(vm);
        }



    }
}
