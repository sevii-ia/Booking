using BookingApp.Interfaces;
using BookingApp.Models.Dtos;
using BookingApp.Models.Entities;
using BookingApp.Services;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Newtonsoft.Json;
using System.Diagnostics;

public class HousingController : Controller
{
    private readonly IUserService _userService;
    private readonly IEmailService _emailService;
    private readonly UserManager<ApplicationUser> _userManager;
    private readonly IListingService _listingService;
    private const string ListingSessionKey = "ListingStepData";
    private readonly IImageService _imageService;

    public HousingController(IUserService userService, 
        IEmailService emailService,
         UserManager<ApplicationUser> userManager,
         IListingService listingService,
         IImageService imageService)
    {
        _userService = userService;
        _emailService = emailService;
        _userManager = userManager;
        _listingService = listingService;
        _imageService = imageService;
    }
 
    [HttpPost]
    public async Task<IActionResult> FinalizeListing()
    {
        var sessionData = HttpContext.Session.GetString(ListingSessionKey);
        if (string.IsNullOrEmpty(sessionData))
            return RedirectToAction("StepThree");

        var dto = JsonConvert.DeserializeObject<ListingCreationDto>(sessionData);
        if (dto == null)
            return RedirectToAction("StepThree");

        var userId = _userManager.GetUserId(User);

        var listingId = await _listingService.CreateListingAsync(dto, userId);

        HttpContext.Session.Remove(ListingSessionKey);

        return RedirectToAction("Details", "Listings", new { id = listingId });
    }

    [HttpGet]
    public IActionResult StepThirteen()
    {
        var sessionData = HttpContext.Session.GetString(ListingSessionKey);
        var listing = !string.IsNullOrEmpty(sessionData)
            ? JsonConvert.DeserializeObject<ListingCreationDto>(sessionData)
            : new ListingCreationDto();

        var model = new StepThirteenViewModel
        {
            PhotoPaths = listing.PhotoPaths
        };

        return View(model);
    }

    [HttpPost]
    public IActionResult StepThirteen(StepThirteenViewModel model, string continueStep)
    {
        if (!ModelState.IsValid)
        {
            return View(model);
        }

        var sessionData = HttpContext.Session.GetString(ListingSessionKey);
        var listing = !string.IsNullOrEmpty(sessionData)
            ? JsonConvert.DeserializeObject<ListingCreationDto>(sessionData)
            : new ListingCreationDto();

        foreach (var file in model.Photos)
        {
            var path = _imageService.SaveImage(file);
            if (path != null)
            {
                listing.PhotoPaths.Add(path);
            }
        }

        HttpContext.Session.SetString(ListingSessionKey, JsonConvert.SerializeObject(listing));
        DebugSession();
        if (!string.IsNullOrEmpty(continueStep))
        {
            return RedirectToAction("FinishListing"); 
        }

        model.PhotoPaths = listing.PhotoPaths;
        return View(model);
    }


    [HttpGet]
    public IActionResult StepTwelve()
    {
        var sessionData = HttpContext.Session.GetString(ListingSessionKey);
        var listing = !string.IsNullOrEmpty(sessionData)
            ? JsonConvert.DeserializeObject<ListingCreationDto>(sessionData)
            : new ListingCreationDto();

        var model = new StepTwelveViewModel
        {
            PricePerDay = listing.PricePerDay
        };
        return View(model);
    }

    [HttpPost]
    public IActionResult StepTwelve(StepTwelveViewModel model, string continueStep)
    {
        if (!ModelState.IsValid)
        {
            return View(model);
        }
        var sessionData = HttpContext.Session.GetString(ListingSessionKey);
        var listing = !string.IsNullOrEmpty(sessionData)
            ? JsonConvert.DeserializeObject<ListingCreationDto>(sessionData)
            : new ListingCreationDto();
        listing.PricePerDay = model.PricePerDay;

        HttpContext.Session.SetString(ListingSessionKey, JsonConvert.SerializeObject(listing));

        DebugSession();

        if (!string.IsNullOrEmpty(continueStep))
        {
            return RedirectToAction("StepThirteen");
        }

        return View(model);
    }
    [HttpGet]
    public IActionResult StepEleven()
    {
        var sessionData = HttpContext.Session.GetString(ListingSessionKey);
        var listing = !string.IsNullOrEmpty(sessionData)
            ? JsonConvert.DeserializeObject<ListingCreationDto>(sessionData)
            : new ListingCreationDto();
        var model = new StepElevenViewModel
        {
            CheckInFrom = listing.CheckInFrom,
            CheckInTo = listing.CheckInTo,
            CheckOutFrom = listing.CheckOutFrom,
            CheckOutTo = listing.CheckOutTo,
        };
        return View(model);
    }
    [HttpPost]
    public IActionResult StepEleven(StepElevenViewModel model, string continueStep)
    {
        if (!ModelState.IsValid)
        {
            return View(model);
        }

        var sessionData = HttpContext.Session.GetString(ListingSessionKey);
        var listing = !string.IsNullOrEmpty(sessionData)
            ? JsonConvert.DeserializeObject<ListingCreationDto>(sessionData)
            : new ListingCreationDto();

        listing.CheckInFrom = (TimeSpan)model.CheckInFrom;
        listing.CheckInTo = (TimeSpan)model.CheckInTo;
        listing.CheckOutFrom = (TimeSpan)model.CheckOutFrom;
        listing.CheckOutTo = (TimeSpan)model.CheckOutTo;

        HttpContext.Session.SetString(ListingSessionKey, JsonConvert.SerializeObject(listing));

        DebugSession();

        if (!string.IsNullOrEmpty(continueStep))
        {
            return RedirectToAction("StepTwelve");
        }

        return View(model);
    }
    [HttpGet]
    public IActionResult StepTen()
    {
        var sessionData = HttpContext.Session.GetString(ListingSessionKey);
        var listing = !string.IsNullOrEmpty(sessionData)
            ? JsonConvert.DeserializeObject<ListingCreationDto>(sessionData)
            : new ListingCreationDto();

        var model = new StepTenViewModel
        {
            Title = listing.Title,
            Description = listing.Description,
            Size = listing.Size
        };

        return View(model);
    }

    [HttpPost]
    public IActionResult StepTen(StepTenViewModel model, string continueStep)
    {
        if (!ModelState.IsValid)
        {
            return View(model);
        }

        var sessionData = HttpContext.Session.GetString(ListingSessionKey);
        var listing = !string.IsNullOrEmpty(sessionData)
            ? JsonConvert.DeserializeObject<ListingCreationDto>(sessionData)
            : new ListingCreationDto();

        listing.Title = model.Title;
        listing.Description = model.Description;
        listing.Size = model.Size;

        HttpContext.Session.SetString(ListingSessionKey, JsonConvert.SerializeObject(listing));

        DebugSession();

        if (!string.IsNullOrEmpty(continueStep))
        {
            return RedirectToAction("StepEleven");
        }

        return View(model);
    }


    [HttpGet]
    public async Task<IActionResult> StepNine()
    {
        var sessionData = HttpContext.Session.GetString(ListingSessionKey);
        var listing = !string.IsNullOrEmpty(sessionData)
            ? JsonConvert.DeserializeObject<ListingCreationDto>(sessionData)
            : new ListingCreationDto();

        var amenities = await _listingService.GetAmenitiesAsync();

        var selectedIdsJson = HttpContext.Session.GetString("SelectedAmenitiesIds");
        var selectedIds = !string.IsNullOrEmpty(selectedIdsJson)
            ? JsonConvert.DeserializeObject<List<int>>(selectedIdsJson)
            : new List<int>();

        var model = new StepNineViewModel
        {
            Amenities = amenities,
            SelectedAmenitiesIds = selectedIds
        };

        return View(model);
    }
    [HttpPost]
    public IActionResult StepNine(StepNineViewModel model, string continueStep)
    {
        HttpContext.Session.SetString("SelectedAmenitiesIds",
            JsonConvert.SerializeObject(model.SelectedAmenitiesIds));
        DebugSession();
        if (!string.IsNullOrEmpty(continueStep))
        {
            return RedirectToAction("StepTen");
        }

        return View(model);
    }
    [HttpGet]
    public async Task<IActionResult> StepEight()
    {
        var sessionData = HttpContext.Session.GetString(ListingSessionKey);
        var listing = !string.IsNullOrEmpty(sessionData)
            ? JsonConvert.DeserializeObject<ListingCreationDto>(sessionData)
            : new ListingCreationDto();

        return View(new StepBedroomsViewModel { Listing = listing });
    }
    [HttpPost]
    public IActionResult StepEight(StepBedroomsViewModel model, string addRoom, string continueStep)
    {
        var sessionData = HttpContext.Session.GetString(ListingSessionKey);
        var listing = !string.IsNullOrEmpty(sessionData)
            ? JsonConvert.DeserializeObject<ListingCreationDto>(sessionData)
            : new ListingCreationDto();

        listing.AllowsChildren = model.Listing?.AllowsChildren ?? false;
        listing.ProvidesCribs = model.Listing?.ProvidesCribs ?? false;
        listing.AllowsPets = model.Listing?.AllowsPets ?? false;
        listing.GuestsCount = model.Listing?.GuestsCount ?? 1;
        listing.BathroomsCount = model.Listing?.BathroomsCount ?? 0;

        if (!string.IsNullOrEmpty(addRoom))
        {
            var sameTypeCount = listing.Bedrooms.Count(b => b.RoomType.StartsWith(model.NewRoomType)) + 1;
            var roomName = model.NewRoomType;
            if (model.NewRoomType == "Спальня") roomName += $" {sameTypeCount}";

            listing.Bedrooms.Add(new ListingBedroomsDto
            {
                RoomType = roomName,
                BedsCount = model.NewBedsCount
            });

            model.NewBedsCount = 1;
            HttpContext.Session.SetString(ListingSessionKey, JsonConvert.SerializeObject(listing));
            return RedirectToAction("StepEight");
        }

        if (!string.IsNullOrEmpty(continueStep))
        {
            bool hasErrors = false;

            if (listing.GuestsCount < 1)
            {
                ModelState.AddModelError("Listing.GuestsCount", "Має бути хоча б 1 гість");
                hasErrors = true;
            }

            if (listing.Bedrooms == null || listing.Bedrooms.Count == 0)
            {
                ModelState.AddModelError("Listing.Bedrooms", "Додайте хоча б одну кімнату");
                hasErrors = true;
            }

            if (hasErrors)
            {
                return View(new StepBedroomsViewModel { Listing = listing });
            }

            HttpContext.Session.SetString(ListingSessionKey, JsonConvert.SerializeObject(listing));
            DebugSession();
            return RedirectToAction("StepNine");
        }

        return View(new StepBedroomsViewModel { Listing = listing });
    }

    [HttpGet]
    public async Task<IActionResult> StepSeven()
    {
        var listingCategories = await _listingService.GetListingCategoriesAsync();
        var vodel = new StepSevenViewModel
        {
            ListingCategories = listingCategories
        };
        return View(vodel);
    }
    [HttpPost]
    public async Task<IActionResult> StepSeven(StepSevenViewModel model)
    {
        if (!ModelState.IsValid)
        {
            model.ListingCategories = await _listingService.GetListingCategoriesAsync();
            return View(model);
        }

        var sessionData = HttpContext.Session.GetString(ListingSessionKey);
        var listing = !string.IsNullOrEmpty(sessionData)
           ? JsonConvert.DeserializeObject<ListingCreationDto>(sessionData)
           : new ListingCreationDto();

        listing.CategoryId = model.CategoryId;

        HttpContext.Session.SetString(ListingSessionKey, JsonConvert.SerializeObject(listing));

        DebugSession();

        return RedirectToAction("StepEight");
    }
    [HttpGet]
    public async Task<IActionResult> StepSix()
    {
        var propertyTypes = await _listingService.GetPropertyTypesAsync();
        var model = new StepSixViewModel
        {
            PropertyTypes = propertyTypes
        };

        return View(model);
    }
    [HttpPost]
    public async Task<IActionResult> StepSix(StepSixViewModel model)
    {
        var sessionData = HttpContext.Session.GetString(ListingSessionKey);
        var listing = !string.IsNullOrEmpty(sessionData)
           ? JsonConvert.DeserializeObject<ListingCreationDto>(sessionData)
           : new ListingCreationDto();

        listing.PropertyTypeId = model.PropertyTypeId;

        HttpContext.Session.SetString(ListingSessionKey, JsonConvert.SerializeObject(listing));

        DebugSession();
        
        return RedirectToAction("StepSeven");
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

        var sessionData = HttpContext.Session.GetString(ListingSessionKey);
        var listing = !string.IsNullOrEmpty(sessionData)
            ? JsonConvert.DeserializeObject<ListingCreationDto>(sessionData)
            : new ListingCreationDto();

        listing.CityId = city.Id;
        listing.AddressId = address.Id;
        listing.Latitude = addressLat;
        listing.Longitude = addressLon;

        HttpContext.Session.SetString(ListingSessionKey, JsonConvert.SerializeObject(listing));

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
        //HttpContext.Session.SetString("StayTypeId", stayTypeId.ToString());
        //DebugSession();
        //return RedirectToAction("StepFive");
        var sessionData = HttpContext.Session.GetString(ListingSessionKey);
        var listing = !string.IsNullOrEmpty(sessionData)
            ? JsonConvert.DeserializeObject<ListingCreationDto>(sessionData)
            : new ListingCreationDto();

        listing.StayTypeId = stayTypeId;

        HttpContext.Session.SetString(ListingSessionKey, JsonConvert.SerializeObject(listing));

        return RedirectToAction("StepFive");
    }

    [HttpGet]
    public IActionResult StepThree()
    {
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

        var sessionData = HttpContext.Session.GetString(ListingSessionKey);
        var listing = !string.IsNullOrEmpty(sessionData)
            ? JsonConvert.DeserializeObject<ListingCreationDto>(sessionData)
            : new ListingCreationDto();

        listing.AvailableFrom = model.AvailableFrom ?? DateTime.Today;
        listing.AcceptLongBookings = model.AcceptLongBookings;

        HttpContext.Session.SetString(ListingSessionKey, JsonConvert.SerializeObject(listing));
        DebugSession();

        return RedirectToAction("StepFour");
    }

    //public IActionResult DebugSession()
    //{

    //    var sessionData = HttpContext.Session.GetString(ListingSessionKey);
    //    if (string.IsNullOrEmpty(sessionData))
    //        return Content("Session is empty");

    //    var listing = JsonConvert.DeserializeObject<ListingCreationDto>(sessionData);
    //    var prettyJson = JsonConvert.SerializeObject(listing, Formatting.Indented);

    //    Console.WriteLine(prettyJson);
    //    return Content(prettyJson, "application/json");
    //}
    public IActionResult DebugSession()
    {
        var allKeys = new List<string> { ListingSessionKey, "SelectedAmenitiesIds" };
        var debugData = new Dictionary<string, object>();

        foreach (var key in allKeys)
        {
            var value = HttpContext.Session.GetString(key);
            if (!string.IsNullOrEmpty(value))
            {
                try
                {
                    var obj = JsonConvert.DeserializeObject(value);
                    debugData[key] = obj;
                }
                catch
                {
                    debugData[key] = value;
                }
            }
            else
            {
                debugData[key] = null;
            }
        }

        var prettyJson = JsonConvert.SerializeObject(debugData, Formatting.Indented);
        Console.WriteLine(prettyJson);
        return Content(prettyJson, "application/json");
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
