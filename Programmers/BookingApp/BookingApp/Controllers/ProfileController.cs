using BookingApp.Interfaces;
using BookingApp.Models.Dtos;
using BookingApp.Models.Entities;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;

[Authorize]
public class ProfileController : Controller
{
    private readonly IUserService _userService;
    private readonly UserManager<ApplicationUser> _userManager;

    public ProfileController(IUserService userService, UserManager<ApplicationUser> userManager)
    {
        _userService = userService;
        _userManager = userManager;
    }

    [HttpGet("/travel-and-reservations")]
    public async Task<IActionResult> Index()
    {
        var userId = int.Parse(_userManager.GetUserId(User));
        var user = await _userService.GetUserProfileAsync(userId);
        var dto = new UpdateUserProfileDto
        {
            FirstName = user.FirstName,
            LastName = user.LastName,
            Sex = user.Sex,
            Birthday = user.Birthday,
            Email = user.Email,
            Citizenship = user.Citizenship,
            OwnerType = user.OwnerType,
            PhoneNumber = user.PhoneNumber,
            // Add others if fetched from DB/user
        };
        return View("~/Views/User/Index.cshtml", dto);
    }

    [HttpGet("/menu")]
    public async Task<IActionResult> Menu()
    {
        var userId = int.Parse(_userManager.GetUserId(User));
        var user = await _userService.GetUserProfileAsync(userId);
        var dto = new UpdateUserProfileDto
        {
            FirstName = user.FirstName,
            LastName = user.LastName,
            Sex = user.Sex,
            Birthday = user.Birthday,
            Email = user.Email,
            Citizenship = user.Citizenship,
            OwnerType = user.OwnerType,
            PhoneNumber = user.PhoneNumber,
            // Add others if fetched from DB/user
        };
        return View("~/Views/User/Menu.cshtml", dto);
    }

    [HttpGet("/profile")]
    public async Task<IActionResult> Profile()
    {
        var userId = int.Parse(_userManager.GetUserId(User));
        var user = await _userService.GetUserProfileAsync(userId);

        var dto = new UpdateUserProfileDto
        {
            FirstName = user.FirstName,
            LastName = user.LastName,
            Sex = user.Sex,
            Birthday = user.Birthday,
            Email = user.Email,
            Citizenship = user.Citizenship,
            OwnerType = user.OwnerType,
            PhoneNumber = user.PhoneNumber
        };
        return View("~/Views/User/Profile.cshtml", dto);
    }

    [HttpPost("/profile")]
    public async Task<IActionResult> Index(UpdateUserProfileDto dto)
    {
        var userId = int.Parse(_userManager.GetUserId(User));
        await _userService.UpdateHostProfileAsync(userId, dto);
        TempData["Message"] = "Дані успішно оновлено ✅";
        return Redirect("/profile");
    }
    [HttpPost("/profile/change-password")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> ChangePassword(string CurrentPassword, string NewPassword, string ConfirmPassword)
    {
        if (string.IsNullOrWhiteSpace(NewPassword) || NewPassword != ConfirmPassword)
        {
            TempData["Error"] = "Паролі не співпадають або пусті.";
            return Redirect("/profile");
        }

        var userId = int.Parse(_userManager.GetUserId(User));
        var dto = new ChangePasswordDto { CurrentPassword = CurrentPassword, NewPassword = NewPassword };
        try
        {
            await _userService.ChangePasswordAsync(userId, dto);
            TempData["Message"] = "Пароль успішно змінено ✅";
        }
        catch (Exception ex)
        {
            TempData["Error"] = ex.Message;
        }
        return Redirect("/profile");
    }
}