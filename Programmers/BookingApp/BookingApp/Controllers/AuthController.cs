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

    //--------------------------------------------------------
    // Запит на відправлення коду
    //[HttpGet]
    //public async Task<IActionResult> TestSendCode(string email)
    //{
    //    if (string.IsNullOrEmpty(email))
    //        return Content("ввести пошту: ?email=test@example.com");

    //    await _userService.SendVerificationCodeAsync(email);
    //    return Content($"Код підтвердження надіслано на {email}");
    //}


}