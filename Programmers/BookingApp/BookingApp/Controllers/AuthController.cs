using Microsoft.AspNetCore.Mvc;
using BookingApp.Models.Dtos;
using BookingApp.Interfaces;

namespace BookingApp.Controllers;

//[ApiController]
//[Route("api/[controller]")]
public class AuthController : Controller
{
    private readonly IUserService _userService;
    private readonly IEmailService _emailService;

    public AuthController(IUserService userService, IEmailService emailService)
    {
        _userService = userService;
        _emailService = emailService;
    }
    [HttpGet]
    public IActionResult Register()
    {
        return View();
    }

    [HttpPost]
    public async Task<IActionResult> Register(RegisterUserDto dto)
    {
        if (!ModelState.IsValid)
            return View(dto);

        try
        {
            var tokens = await _userService.RegisterAsync(dto);
            return RedirectToAction("Index", "Home");
        }
        catch (Exception ex)
        {
            ModelState.AddModelError("", ex.Message);
            return View(dto);
        }
    }


    [HttpGet]
    public IActionResult Login()
    {
        return View();
    }

    [HttpPost]
    public async Task<IActionResult> Login(LoginUserDto dto)
    {
        if (!ModelState.IsValid)
            return View(dto);

        try
        {
            var tokens = await _userService.LoginAsync(dto);
            return RedirectToAction("Index", "Home");
        }
        catch (Exception ex)
        {
            ModelState.AddModelError("", ex.Message);
            return View(dto);
        }
    }

    [HttpGet]
    public IActionResult ForgotPassword()
    {
        return View();
    }
    [HttpPost]
    public async Task<IActionResult> SendResetCode(string email)
    {
        if (string.IsNullOrEmpty(email))
        {
            ModelState.AddModelError(nameof(email), "Введіть email");
            return View("ForgotPassword");
        }

        try
        {
            await _userService.SendPasswordResetCodeAsync(email);
            return RedirectToAction("UserConfirmation", new { email });
        }
        catch (Exception ex)
        {
            ModelState.AddModelError(string.Empty, ex.Message);
            return View("ForgotPassword");
        }
    }
    [HttpGet]
    public IActionResult UserConfirmation(string email)
    {
        if (string.IsNullOrWhiteSpace(email))
        {
            TempData["Error"] = "Email не передано.";
            return RedirectToAction("ForgotPassword");
        }

        return View(new VerifyResetCodeDto { Email = email });
    }

    [HttpPost]
    public async Task<IActionResult> UserConfirmation(VerifyResetCodeDto dto)
    {
        dto.Code = string.Concat(Request.Form["CodeDigits"]);
        if (!ModelState.IsValid)
            return View(dto);


        var isValid = await _userService.ValidatePasswordResetCodeAsync(dto.Email, dto.Code);

        if (!isValid)
        {
            ModelState.AddModelError(string.Empty, "Неправильний код підтвердження.");
            return View(dto);
        }

        TempData["ResetEmail"] = dto.Email;
        return RedirectToAction("ResetPassword");
    }
    [HttpGet]
    public async Task<IActionResult> ResendCode(string email)
    {
        if (string.IsNullOrWhiteSpace(email))
        {
            return BadRequest("Email не вказано");
        }

        try
        {
            await _userService.SendPasswordResetCodeAsync(email);
            TempData["Info"] = "Код повторно надіслано на вашу пошту.";
            return RedirectToAction("UserConfirmation", new { email });
        }
        catch (Exception ex)
        {
            TempData["Error"] = ex.Message;
            return RedirectToAction("ForgotPassword");
        }
    }



}