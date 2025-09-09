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
    private readonly SignInManager<ApplicationUser> _signInManager;

    public ProfileController(
        IUserService userService,
        UserManager<ApplicationUser> userManager,
        SignInManager<ApplicationUser> signInManager)
    {
        _userService = userService;
        _userManager = userManager;
        _signInManager = signInManager;
    }

    [HttpGet("/favorite")]
    public async Task<IActionResult> FavoritiesAsync()
    {
        var userId = int.Parse(_userManager.GetUserId(User));
        var user = await _userService.GetUserProfileAsync(userId);
        return View("~/Views/User/Favorities.cshtml", user);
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
            Birthday = user.Birthday.Value.Year == 1 ? DateTime.Now : user.Birthday,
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
        // Перевірка, що новий пароль введено і він збігається з підтвердженням
        if (string.IsNullOrWhiteSpace(NewPassword) || NewPassword != ConfirmPassword)
        {
            TempData["Error"] = "Паролі не співпадають або пусті.";
            return Redirect("/profile");
        }

        // Отримуємо поточного користувача
        var user = await _userManager.GetUserAsync(User);
        if (user == null)
        {
            TempData["Error"] = "Користувача не знайдено.";
            return Redirect("/profile");
        }

        // Перевірка поточного пароля
        var isCurrentPasswordValid = await _userManager.CheckPasswordAsync(user, CurrentPassword);
        if (!isCurrentPasswordValid)
        {
            TempData["Error"] = "Поточний пароль невірний.";
            return Redirect("/profile");
        }

        // Зміна пароля
        var result = await _userManager.ChangePasswordAsync(user, CurrentPassword, NewPassword);
        if (result.Succeeded)
        {
            TempData["Message"] = "Пароль успішно змінено ✅";
            // Оновлюємо сесію, щоб користувач залишився залогіненим
            await _signInManager.RefreshSignInAsync(user);
        }
        else
        {
            TempData["Error"] = string.Join("; ", result.Errors.Select(e => e.Description));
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
            ModelState.AddModelError("", "Код неправильний або прострочений.");
            return View("~/Views/User/EnterPasswordChangeCode.cshtml");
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

        TempData.Keep("UserEmail");
        return View("~/Views/User/SetNewPassword.cshtml", new ChangePasswordDto());
    }

    [HttpPost("/profile/set-new-password")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> SetNewPassword(ChangePasswordDto model)
    {
        if (!ModelState.IsValid)
            return View("~/Views/User/SetNewPassword.cshtml", model);

        var user = await _userManager.GetUserAsync(User);
        if (user == null)
        {
            ModelState.AddModelError("", "Користувача не знайдено.");
            return View("~/Views/User/SetNewPassword.cshtml", model);
        }

        // Перевірка поточного пароля
        var isCurrentPasswordValid = await _userManager.CheckPasswordAsync(user, model.CurrentPassword);
        if (!isCurrentPasswordValid)
        {
            ModelState.AddModelError(nameof(model.CurrentPassword), "Поточний пароль невірний.");
            return View("~/Views/User/SetNewPassword.cshtml", model);
        }

        // Зміна пароля
        var result = await _userManager.ChangePasswordAsync(user, model.CurrentPassword, model.NewPassword);
        if (result.Succeeded)
        {
            TempData["Message"] = "Пароль успішно змінено ✅";
            await _signInManager.RefreshSignInAsync(user);
            return Redirect("/profile");
        }

        foreach (var error in result.Errors)
            ModelState.AddModelError("", error.Description);

        return View("~/Views/User/SetNewPassword.cshtml", model);
    }
}

