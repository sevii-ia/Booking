using BookingApp.Interfaces;
using BookingApp.Models.Entities;
using BookingApp.Models.ViewModels;
using BookingApp.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Newtonsoft.Json;

namespace BookingApp.Controllers
{
    [Authorize]
    public class BookingController : Controller
    {

        private readonly IRepository<Listing> _listingRepository;
        private readonly IRepository<Booking> _bookingRepository;
        private readonly IListingService _listingService;
        private readonly UserManager<ApplicationUser> _userManager;
        public BookingController(IRepository<Listing> listingRepo, 
            IListingService listingService, 
            UserManager<ApplicationUser> userManager,
            IRepository<Booking> bookingrepository)
        {
             _listingRepository = listingRepo;   
            _listingService = listingService;
            _userManager = userManager;
            _bookingRepository = bookingrepository;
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

        [HttpGet("booking/confirmation/{id}")]
        public async Task<IActionResult> BookingConfirmation(int id)
        {

            return View();
        }



        [HttpGet("booking/step3/{listingId}")]
        public async Task<IActionResult> Step3Async(int listingId)
        {
            var booking = GetBookingFromSession() ?? new BookingViewModel();
            booking.ListingId = listingId;

            var listingVm = await _listingService.GetListingForBookingAsync(listingId);
            ViewBag.Listing = listingVm;
            ViewBag.Booking = booking;
            return View(booking);
        }

        [HttpPost("booking/step3")]
        public async Task<IActionResult> Step3Async(BookingViewModel model, [FromServices] IEmailService emailService)
        {
            if (!ModelState.IsValid)
            {
                var listingVm = await _listingService.GetListingForBookingAsync(model.ListingId);
                ViewBag.Listing = listingVm;
                return View(model);
            }

            var sessionBooking = GetBookingFromSession();

            sessionBooking.CardHolderName = model.CardHolderName;
            sessionBooking.CardNumber = model.CardNumber;
            sessionBooking.Expiration = model.Expiration;
            sessionBooking.Cvc = model.Cvc;
            sessionBooking.ReceiveConfirmationEmail = model.ReceiveConfirmationEmail;
            sessionBooking.ForAnotherPerson = model.ForAnotherPerson;

            SaveBookingToSession(sessionBooking);

            var bookingEntity = new Booking
            {
                ListingId = sessionBooking.ListingId,
                CheckInDate = sessionBooking.CheckInDate,
                CheckOutDate = sessionBooking.CheckOutDate,
                GuestsCount = sessionBooking.GuestsCount,
                TotalPrice = sessionBooking.TotalPrice,
                EstimatedArrivalTime = sessionBooking.EstimatedArrivalTime,
                Comment = sessionBooking.Comment,
                FirstName = sessionBooking.FirstName,
                LastName = sessionBooking.LastName,
                Email = sessionBooking.Email,
                PhoneNumber = sessionBooking.PhoneNumber,
                Country = sessionBooking.Country,
                ReceiveConfirmationEmail = sessionBooking.ReceiveConfirmationEmail,
                ForAnotherPerson = sessionBooking.ForAnotherPerson,
                CardHolderName = sessionBooking.CardHolderName,
                CardNumber = HashCardNumber(sessionBooking.CardNumber),
                Expiration = sessionBooking.Expiration,
                Cvc = HashCvc(sessionBooking.Cvc),
                CreatedAt = DateTime.UtcNow,
                Status = BookingStatus.Pending
            };

            if (User.Identity?.IsAuthenticated == true)
            {
                var user = await _userManager.GetUserAsync(User);
                if (user != null)
                    bookingEntity.ClientId = user.Id;
            }

            await _bookingRepository.AddAsync(bookingEntity);
            await _bookingRepository.SaveAsync();

            if (sessionBooking.ReceiveConfirmationEmail)
            {
                var listingVm = await _listingService.GetListingForBookingAsync(bookingEntity.ListingId);

                var formattedPrice = bookingEntity.TotalPrice.ToString("C");
                var arrivalTime = bookingEntity.EstimatedArrivalTime is TimeSpan ts
                    ? ts.ToString(@"hh\:mm")
                    : "-";

                var firstPhoto = listingVm.PhotosUrls?.FirstOrDefault()?.TrimStart('/') ?? "";
                var photoUrl = !string.IsNullOrEmpty(firstPhoto)
                    ? $"{Request.Scheme}://{Request.Host}/{firstPhoto}"   
                    : $"https://via.placeholder.com/300x200?text={Uri.EscapeDataString(listingVm.Title)}";

                var bookingsUrl = $"{Request.Scheme}://{Request.Host}/bookings";

                var body = $@"
                 <html>
                     <body style='font-family: Arial, sans-serif; background-color: #f4f6f8; padding: 30px;'>
                         <div style='max-width: 650px; margin: auto; background: #ffffff; border-radius: 12px; padding: 30px; box-shadow: 0 4px 20px rgba(0,0,0,0.08);'>
                             <h1 style='color: #09B3C8; font-size: 28px; margin-bottom: 15px; text-align: center;'>Бронювання підтверджено!</h1>
                             <p style='color: #333333; font-size: 16px; line-height: 1.5; text-align: center; margin-bottom: 30px;'>
                                 Дякуємо, <strong>{bookingEntity.FirstName}</strong>! Ваше бронювання успішно підтверджено.
                             </p>

                             <!-- Картка бронювання -->
                             <div style='border: 1px solid #e0e0e0; border-radius: 10px; overflow: hidden; display: flex;'>
                                 <div style='flex: 1; background-image: url({photoUrl}); background-size: cover; background-position: center; min-height: 120px;'></div>
                                 <div style='flex: 2; padding: 20px;'>
                                     <h2 style='margin: 0 0 10px 0; font-size: 20px; color: #222222;'>{listingVm.Title}</h2>
                                     <p style='margin: 5px 0; font-size: 14px; color: #555555;'><strong>Ціна:</strong> {formattedPrice}</p>
                                     <p style='margin: 5px 0; font-size: 14px; color: #555555;'><strong>Дата в’їзду:</strong> {bookingEntity.CheckInDate:dd.MM.yyyy}</p>
                                     <p style='margin: 5px 0; font-size: 14px; color: #555555;'><strong>Час в’їзду:</strong> {arrivalTime}</p>
                                 </div>
                             </div>

                             <!-- Кнопка Переглянути -->
                             <div style='text-align: center; margin-top: 30px;'>
                                 <a href='{bookingsUrl}'
                                    style='display: inline-block; background-color: #09B3C8; color: #ffffff; text-decoration: none; padding: 14px 28px; border-radius: 8px; font-weight: bold; font-size: 16px;'>
                                    Переглянути бронювання
                                 </a>
                             </div>

                             <p style='margin-top: 25px; font-size: 12px; color: #999999; text-align: center;'>
                                 Якщо ви не робили цього бронювання, ігноруйте цей лист.
                             </p>
                         </div>
                     </body>
                 </html>
                 ";

                await emailService.SendEmailAsync(new string[] { bookingEntity.Email! }, $"Підтвердження бронювання: {listingVm.Title}", body, isHtml: true);
            }

            HttpContext.Session.Remove("BookingData");

            return RedirectToAction("BookingConfirmation", new { id = bookingEntity.Id });
        }


        private string HashCardNumber(string cardNumber) => Convert.ToBase64String(System.Text.Encoding.UTF8.GetBytes(cardNumber));
        private string HashCvc(string cvc) => Convert.ToBase64String(System.Text.Encoding.UTF8.GetBytes(cvc));

        [HttpGet("booking/step2/{listingId}")]
        public async Task<IActionResult> Step2Async(int listingId)
        {
            var booking = GetBookingFromSession() ?? new BookingViewModel();
            booking.ListingId = listingId;

            var listingVm = await _listingService.GetListingForBookingAsync(listingId);
            ViewBag.Listing = listingVm;

            if (User.Identity?.IsAuthenticated == true)
            {
                var user = await _userManager.GetUserAsync(User);
                if (user != null)
                {
                    booking.FirstName = user.FirstName;
                    booking.LastName = user.LastName;
                    booking.Email = user.Email;
                    booking.PhoneNumber = user.PhoneNumber;
                    booking.Country = user.Citizenship ?? string.Empty;
                }
            }

            return View(booking);
        }

        [HttpPost("booking/step2")]
        public async Task<IActionResult> Step2Async(BookingViewModel model, bool updateAccount = false)
        {
            if (!ModelState.IsValid)
            {
                var listingVm = await _listingService.GetListingForBookingAsync(model.ListingId);
                ViewBag.Listing = listingVm;
                return View(model);
            }

            if (User.Identity?.IsAuthenticated == true && updateAccount)
            {
                var user = await _userManager.GetUserAsync(User);
                if (user != null)
                {
                    user.FirstName = model.FirstName;
                    user.LastName = model.LastName;
                    user.Email = model.Email;
                    user.PhoneNumber = model.PhoneNumber;
                    user.Citizenship = model.Country;

                    var result = await _userManager.UpdateAsync(user);
                    if (!result.Succeeded)
                    {
                        foreach (var error in result.Errors)
                            ModelState.AddModelError(string.Empty, error.Description);

                        var listingVm = await _listingService.GetListingForBookingAsync(model.ListingId);
                        ViewBag.Listing = listingVm;
                        return View(model);
                    }
                }
            }
            var sessionBooking = GetBookingFromSession() ?? new BookingViewModel();

            sessionBooking.FirstName = model.FirstName;
            sessionBooking.LastName = model.LastName;
            sessionBooking.Email = model.Email;
            sessionBooking.PhoneNumber = model.PhoneNumber;
            sessionBooking.Country = model.Country;
            sessionBooking.Comment = model.Comment;
            sessionBooking.EstimatedArrivalTime = model.EstimatedArrivalTime;
            //sessionBooking.GuestsCount = model.GuestsCount;
            //sessionBooking.CheckInDate = model.CheckInDate;
            //sessionBooking.CheckOutDate = model.CheckOutDate;
            //sessionBooking.TotalPrice = model.TotalPrice;
            sessionBooking.ForAnotherPerson = model.ForAnotherPerson;
            sessionBooking.ReceiveConfirmationEmail = model.ReceiveConfirmationEmail;

            SaveBookingToSession(sessionBooking);
            DebugSession();
            return RedirectToAction("Step3", new { listingId = model.ListingId });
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

            var overlappingBookings = await _bookingRepository
                .GetAsync(b =>
                    b.ListingId == model.ListingId &&
                    b.Status != BookingStatus.Cancelled &&
                    model.CheckInDate < b.CheckOutDate &&
                    model.CheckOutDate > b.CheckInDate);

            if (overlappingBookings.Any())
            {
                var nextAvailableDate = overlappingBookings
                    .OrderByDescending(b => b.CheckOutDate)
                    .First().CheckOutDate;

                ModelState.AddModelError("",
                    $"На вибрані дати помешкання вже заброньоване. " +
                    $"Найближча доступна дата для бронювання: {nextAvailableDate:dd.MM.yyyy}");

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

                if (booking == null)
                {
                    Console.WriteLine("BookingData десеріалізувалося як null.");
                    return;
                }

                var props = typeof(BookingViewModel).GetProperties();
                foreach (var prop in props)
                {
                    var value = prop.GetValue(booking);
                    Console.WriteLine($"{prop.Name}: {value}");
                }

                Console.WriteLine("=====================");
            }
            catch (Exception ex)
            {
                Console.WriteLine("Помилка при десеріалізації BookingData: " + ex.Message);
            }
        }

    }
}