using BookingApp.Interfaces;
using BookingApp.Models.Dtos;
using BookingApp.Models.Entities;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Newtonsoft.Json;

public class HousingController : Controller
{
    private readonly IUserService _userService;
    private readonly IEmailService _emailService;
    private readonly UserManager<ApplicationUser> _userManager;

    private const string ListingSessionKey = "ListingStepData";

    public HousingController(IUserService userService, 
        IEmailService emailService,
         UserManager<ApplicationUser> userManager)
    {
        _userService = userService;
        _emailService = emailService;
        _userManager = userManager;
    }
    [HttpGet]
    public IActionResult StepThree()
    {
        var sessionData = HttpContext.Session.GetString(ListingSessionKey);
        StepThreeDto model = new StepThreeDto();

        if (!string.IsNullOrEmpty(sessionData))
        {
            model = JsonConvert.DeserializeObject<StepThreeDto>(sessionData);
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

        HttpContext.Session.SetString("AvailableFrom", model.AvailableFrom.Value.ToString("O"));
        HttpContext.Session.SetString("AcceptLongBookings", model.AcceptLongBookings.ToString());
        DebugSession();
        return RedirectToAction("StepFour");
    }

    public IActionResult DebugSession()
    {
        var availableFrom = HttpContext.Session.GetString("AvailableFrom");
        var acceptLongBookings = HttpContext.Session.GetString("AcceptLongBookings");
        Console.WriteLine($"AvailableFrom: {availableFrom}, AcceptLongBookings: {acceptLongBookings}");

        return Content($"AvailableFrom: {availableFrom}, AcceptLongBookings: {acceptLongBookings}");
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
        // return View(new VerifyUserCodeDto { Email = "osadets_ak21@nuwm.edu.ua" });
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
            return RedirectToAction("Login", "Auth");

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
