using BookingApp.Interfaces;
using BookingApp.Models.Dtos;
using BookingApp.Models.Entities;
using BookingApp.Models.ViewModels;
using BookingApp.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;

[Authorize]
public class ProfileController : Controller
{
    private readonly IUserService _userService;
    private readonly UserManager<ApplicationUser> _userManager;
    private readonly SignInManager<ApplicationUser> _signInManager;
    private readonly IFavoriteService _favoriteService;
    private readonly IRepository<Booking> _bookingRepository;

    public ProfileController(
        IUserService userService,
        UserManager<ApplicationUser> userManager,
        SignInManager<ApplicationUser> signInManager,
        IFavoriteService favoriteService,
        IRepository<Booking> bookingRepository)
    {
        _userService = userService;
        _userManager = userManager;
        _signInManager = signInManager;
        _favoriteService = favoriteService;
        _bookingRepository = bookingRepository;
    }
    [HttpGet("/news-letter")]
    public async Task<IActionResult> Newsletter()
    {
        var user = await _userManager.GetUserAsync(User);
        ViewData["CurrentUser"] = user;
        return View("~/Views/User/Newsletter.cshtml", user);
    }
    [HttpGet("/my-listings")]
    public async Task<IActionResult> MyListings()
    {

        var user = await _userManager.GetUserAsync(User);
        if (user == null)
            return RedirectToAction("Login", "Auth");

        var roles = await _userManager.GetRolesAsync(user);
        if (!roles.Contains("Host"))
            return RedirectToAction("RegisterHost", "Auth");
        ViewData["CurrentUser"] = user;

        var listings = await _userService.GetUserListingsAsync(user.Id);

        var favoriteIds = await _favoriteService.GetUserFavoritesAsync(user.Id);
        foreach (var listing in listings)
        {
            listing.IsFavorite = favoriteIds.Contains(listing.Id);
        }
        return View("~/Views/User/MyListings.cshtml", listings);

    }
    [HttpGet("/favorite")]
    public async Task<IActionResult> FavoritiesAsync()
    {
        var userId = int.Parse(_userManager.GetUserId(User));
        var user = await _userService.GetUserProfileAsync(userId);

        var favoritesCards = await _favoriteService.GetUserFavoritesCardsAsync(userId);
        var favoriteIds = await _favoriteService.GetUserFavoritesAsync(userId);

        foreach (var card in favoritesCards)
        {
            card.IsFavorite = favoriteIds.Contains(card.Id);
        }

        var vm = new FavoritiesViewModel
        {
            User = user,
            Favorites = favoritesCards
        };

        ViewData["CurrentUser"] = user;

        return View("~/Views/User/Favorities.cshtml", vm);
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
            PhoneNumber = user.PhoneNumber
        };
        return View("~/Views/User/Booking.cshtml", dto);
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
            PhoneNumber = user.PhoneNumber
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
            Birthday = user.Birthday.HasValue
                ? (user.Birthday.Value.Year == 1 ? DateTime.Now : user.Birthday)
                : DateTime.Now,
            Email = user.Email,
            Citizenship = user.Citizenship,
            OwnerType = user.OwnerType,
            PhoneNumber = user.PhoneNumber,
            UserName = user.UserName,
            UserPhotoUrl = user.UserPhotoUrl
        };
        return View("~/Views/User/Profile.cshtml", dto);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> UpdateProfile(UpdateUserProfileDto dto)
    {
        if (!ModelState.IsValid)
        {
            var errors = ModelState.Values
                .SelectMany(v => v.Errors)
                .Select(e => e.ErrorMessage);
            TempData["Error"] = string.Join("; ", errors);
            return View("~/Views/User/Profile.cshtml", dto);
        }

        var userId = int.Parse(_userManager.GetUserId(User));

        var result = await _userService.UpdateUserAsync(userId, dto);

        if (!result.Succeeded)
        {
            TempData["Error"] = string.Join("; ", result.Errors.Select(e => e.Description));
            return View("~/Views/User/Profile.cshtml", dto);
        }
        var updatedUser = await _userManager.FindByIdAsync(userId.ToString());
        await _signInManager.RefreshSignInAsync(updatedUser);

        TempData["Message"] = "Дані успішно оновлено ✅";
        return RedirectToAction("Profile");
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
    [HttpPost("/profile/request-password-change")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> RequestPasswordChange()
    {
        var user = await _userManager.GetUserAsync(User);
        if (user == null)
        {
            TempData["Error"] = "Користувача не знайдено.";
            return Redirect("/profile");
        }

        await _userService.SendPasswordResetCodeAsync(user.Email);
        TempData["UserEmail"] = user.Email;
        return RedirectToAction("EnterPasswordChangeCode");
    }
    [HttpGet("/profile/enter-password-change-code")]
    public IActionResult EnterPasswordChangeCode()
    {
        return View("~/Views/User/EnterPasswordChangeCode.cshtml");
    }

    [HttpPost("/profile/verify-password-change-code")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> VerifyPasswordChangeCode(string code)
    {
        var email = TempData["UserEmail"]?.ToString();
        if (string.IsNullOrEmpty(email))
        {
            TempData["Error"] = "Сесія зміни пароля втрачена.";
            return Redirect("/profile");
        }

        var isValid = await _userService.ValidatePasswordResetCodeAsync(email, code);
        if (!isValid)
        {
            TempData["Error"] = "Невірний код.";
            return RedirectToAction("EnterPasswordChangeCode");
        }

        TempData["UserEmail"] = email;
        return RedirectToAction("SetNewPassword");
    }
    [HttpGet("/profile/set-new-password")]
    public IActionResult SetNewPassword()
    {
        var email = TempData["UserEmail"]?.ToString();
        if (string.IsNullOrEmpty(email))
        {
            TempData["Error"] = "Сесія зміни пароля втрачена.";
            return Redirect("/profile");
        }
        return View("~/Views/User/SetNewPassword.cshtml", new ResetPasswordDto { Email = email });
    }

    [HttpPost("/profile/set-new-password")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> SetNewPassword(ResetPasswordDto dto)
    {
        if (!ModelState.IsValid)
            return View("~/Views/User/SetNewPassword.cshtml", dto);

        try
        {
            await _userService.ResetPasswordAsync(dto);
            TempData["Message"] = "Пароль успішно змінено ✅";
            return Redirect("/profile");
        }
        catch (Exception ex)
        {
            TempData["Error"] = ex.Message;
            return View("~/Views/User/SetNewPassword.cshtml", dto);
        }
    }

    [HttpGet("/bookings")]
    public async Task<IActionResult> Bookings()
    {
        var userId = int.Parse(_userManager.GetUserId(User));
        var user = await _userService.GetUserProfileAsync(userId);
        var bookings = await _userService.GetUserBookingsAsync(userId);

        var vm = new BookingsPageViewModel
        {
            User = user,
            Bookings = bookings
        };
        ViewData["CurrentUser"] = user;

        return View("~/Views/User/Booking.cshtml", vm);
    }

    [HttpPost("/bookings/update-status")]
    [Authorize(Roles = "Host")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> UpdateBookingStatus(int bookingId, string newStatus)
    {
        try
        {
            var userId = int.Parse(_userManager.GetUserId(User));
            await _userService.UpdateBookingStatusAsync(bookingId, newStatus, userId);
            TempData["Message"] = "Статус бронювання успішно оновлено ✅";
        }
        catch (Exception ex)
        {
            TempData["Error"] = ex.Message;
        }
        return RedirectToAction("Bookings");
    }
    [HttpPost]
    [ValidateAntiForgeryToken]
    [Authorize] 
    public async Task<IActionResult> Cancel(int id)
    {
        try
        {
            var userId = int.Parse(_userManager.GetUserId(User));

            var booking = await _bookingRepository.GetByIdAsync(id);
            if (booking == null)
            {
                return RedirectToAction("Bookings", "Profile");
            }

            if (booking.ClientId != userId)
            {
                return RedirectToAction("Bookings", "Profile");
            }

            if (booking.Status == BookingStatus.Cancelled || booking.Status == BookingStatus.Completed)
            {
                return RedirectToAction("Bookings", "Profile");
            }

            booking.Status = BookingStatus.Cancelled;
            await _bookingRepository.UpdateAsync(booking);

            TempData["Message"] = "Бронювання успішно скасовано ✅";
        }
        catch (Exception ex)
        {
            TempData["Error"] = ex.Message;
        }

        return RedirectToAction("Bookings", "Profile");
    }

}
