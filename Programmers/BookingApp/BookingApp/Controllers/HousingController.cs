using BookingApp.Interfaces;
using BookingApp.Models.Dtos;
using BookingApp.Models.Entities;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Newtonsoft.Json;

public class HousingController : Controller
{
    private readonly IUserService _userService;
    private readonly IEmailService _emailService;
    private readonly UserManager<ApplicationUser> _userManager;
    private readonly IListingService _listingService;
    private const string ListingSessionKey = "ListingStepData";

    public HousingController(IUserService userService, 
        IEmailService emailService,
         UserManager<ApplicationUser> userManager,
         IListingService listingService)
    {
        _userService = userService;
        _emailService = emailService;
        _userManager = userManager;
        _listingService = listingService;
    }
    [HttpGet]
    public IActionResult StepFive()
    {
        return View(new StepFiveDto());
    }
    [HttpPost]
    public async Task<IActionResult> StepFive(StepFiveDto model, [FromServices] IGeocodingService geocodingService)
    {
        if (!ModelState.IsValid)
            return View(model);

        var cityCoords = await geocodingService.GetCityCoordinatesAsync(model.City, model.Country);

        if (cityCoords == null)
        {
            ModelState.AddModelError("", "Не вдалося знайти координати для міста.");
            return View(model);
        }

        double cityLat = cityCoords.Value.lat;
        double cityLon = cityCoords.Value.lon;

        var addressCoords = await geocodingService.GetAddressCoordinatesAsync(model.Street, model.City, model.Country, model.ZipCode);

        if (addressCoords == null)
        {
            ModelState.AddModelError("", "Не вдалося знайти координати для цієї адреси.");
            return View(model);
        }

        double addressLat = addressCoords.Value.lat;
        double addressLon = addressCoords.Value.lon;

        var country = await _listingService.GetOrCreateCountryAsync(model.Country);
        var region = await _listingService.GetOrCreateRegionAsync(model.Region, country.Id);
        var city = await _listingService.GetOrCreateCityAsync(model.City, region.Id, cityLat, cityLon);
        var address = await _listingService.GetOrCreateAddressAsync(model.Street, model.ZipCode, model.ApartmentInfo, city.Id, addressLat, addressLon);

        var listingData = new ListingCreationDto
        {
            CityId = city.Id,
            AddressId = address.Id,
            Latitude = addressLat,
            Longitude = addressLon
        };

        HttpContext.Session.SetString("ListingStepData", JsonConvert.SerializeObject(listingData));
        DebugSession();
        return RedirectToAction("StepSix");
    }


    [HttpGet]
    public async Task<IActionResult> StepFour()
    {
        var stayTypes = await _listingService.GetStayTypesAsync();

        stayTypes = stayTypes.Take(2).ToList();

        var model = new StepFourViewModel
        {
            StayTypes = stayTypes
        };

        return View(model);
    }

    [HttpPost]
    public IActionResult StepFour(int stayTypeId)
    {
        HttpContext.Session.SetString("StayTypeId", stayTypeId.ToString());
        DebugSession();
        return RedirectToAction("StepFive");
    }

    [HttpGet]
    public IActionResult StepThree()
    {
        //var sessionData = HttpContext.Session.GetString(ListingSessionKey);
        //StepThreeDto model = new StepThreeDto();

        //if (!string.IsNullOrEmpty(sessionData))
        //{
        //    model = JsonConvert.DeserializeObject<StepThreeDto>(sessionData);
        //}

        //return View(model);
        var sessionData = HttpContext.Session.GetString(ListingSessionKey);
        StepThreeDto model = new StepThreeDto();

        if (!string.IsNullOrEmpty(sessionData))
        {
            var listing = JsonConvert.DeserializeObject<ListingCreationDto>(sessionData);
            if (listing != null)
            {
                model = new StepThreeDto
                {
                    AvailableFrom = listing.AvailableFrom,
                    AcceptLongBookings = listing.AcceptLongBookings
                };
            }
        }

        return View(model);
    }

    [HttpPost]
    public IActionResult StepThree(StepThreeDto model)
    {
        if (model.DateOption == "365" && model.AvailableFrom.HasValue && model.AvailableFrom.Value.Date != DateTime.Today)
        {
            ModelState.AddModelError("", "Ви вибрали 365 днів і вказали власну дату. Оберіть щось одне.");
            return View(model);
        }

        if (model.DateOption == "custom" && !model.AvailableFrom.HasValue)
        {
            ModelState.AddModelError("", "Будь ласка, оберіть дату.");
            return View(model);
        }

        if (string.IsNullOrWhiteSpace(model.DateOption))
        {
            ModelState.AddModelError("", "Будь ласка, виберіть варіант або вкажіть дату.");
            return View(model);
        }

        if (model.DateOption == "365")
            model.AvailableFrom = DateTime.Today;

        //HttpContext.Session.SetString("AvailableFrom", model.AvailableFrom.Value.ToString("O"));
        //HttpContext.Session.SetString("AcceptLongBookings", model.AcceptLongBookings.ToString());
        //DebugSession();
        //return RedirectToAction("StepFour");
        var sessionData = HttpContext.Session.GetString(ListingSessionKey);
        var listing = !string.IsNullOrEmpty(sessionData)
            ? JsonConvert.DeserializeObject<ListingCreationDto>(sessionData)
            : new ListingCreationDto();

        // 2. Оновлюємо тільки потрібні поля
        listing.AvailableFrom = model.AvailableFrom.Value;
        listing.AcceptLongBookings = model.AcceptLongBookings;

        // 3. Записуємо назад у Session
        HttpContext.Session.SetString(ListingSessionKey, JsonConvert.SerializeObject(listing));
        DebugSession();

        return RedirectToAction("StepFour");
    }

    public IActionResult DebugSession()
    {
        var availableFrom = HttpContext.Session.GetString("AvailableFrom");
        var acceptLongBookings = HttpContext.Session.GetString("AcceptLongBookings");
        var StayTypeId = HttpContext.Session.GetString("StayTypeId");
        var ListingStepData = HttpContext.Session.GetString("ListingStepData");
        Console.WriteLine($"AvailableFrom: {availableFrom}, AcceptLongBookings: {acceptLongBookings}, StayType:{StayTypeId}, ListingStepData:{ListingStepData}");

        return Content($"AvailableFrom: {availableFrom}, AcceptLongBookings: {acceptLongBookings}, StayType:{StayTypeId}, ListingStepData:{ListingStepData}");
    }



    [HttpGet]
    [ActionName("StepOne")]
    public IActionResult StepOne(string email)
    {
        if (string.IsNullOrEmpty(email))
            email = TempData.Peek("Email")?.ToString();

        if (string.IsNullOrEmpty(email))
            return RedirectToAction("RegisterHost", "Auth");

        return View(new VerifyUserCodeDto { Email = email });
        //return View(new VerifyUserCodeDto { Email = "osadets_ak21@nuwm.edu.ua" });
    }

    [HttpPost]
    public async Task<IActionResult> StepOne(VerifyUserCodeDto dto)
    {
        dto.Code = string.Concat(Request.Form["CodeDigits"]);
        ModelState.Remove(nameof(dto.Code));
        TryValidateModel(dto);

        if (!ModelState.IsValid)
            return View(dto);

        var isValid = await _userService.ValidatePasswordResetCodeAsync(dto.Email, dto.Code);
        if (!isValid)
        {
            ModelState.AddModelError(string.Empty, "Неправильний код підтвердження.");
            return View(dto);
        }
        TempData["Email"] = dto.Email;
        return RedirectToAction("StepTwo");
    }
    
    [HttpGet]
    public async Task<IActionResult> ResendCode(string email)
    {
        if (string.IsNullOrEmpty(email))
            return BadRequest("Email не вказано");
        Console.WriteLine($"ResendCode called with email: {email}");

        try
        {
            await _userService.SendPasswordResetCodeAsync(email);
            TempData["Info"] = "Код повторно надіслано на вашу пошту.";
            return RedirectToAction("StepOne", new { email });
        }
        catch (Exception ex)
        {
            TempData["Error"] = ex.Message;
            return RedirectToAction("StepOne", new { email });
        }
    }
    [HttpGet]
    public async Task<IActionResult> StepTwo()
    {
        var user = await _userManager.GetUserAsync(User);
        if (user == null)
            return RedirectToAction("RegisterHost", "Auth");

        var model = new UpdateUserProfileDto
        {
            OwnerType = user.OwnerType,
            LastName = user.LastName,
            Birthday = user.Birthday
        };

        return View(model);
    }

    [HttpPost]
    public async Task<IActionResult> StepTwo(UpdateUserProfileDto dto)
    {
        if (!ModelState.IsValid)
            return View(dto);

        var user = await _userManager.GetUserAsync(User);
        if (user == null)
            return RedirectToAction("Login", "Auth");

        await _userService.UpdateHostProfileAsync(user.Id, dto);

        TempData["Success"] = "Профіль оновлено";
        return RedirectToAction("StepThree");
    }




}
