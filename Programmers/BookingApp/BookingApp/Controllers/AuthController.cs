using Microsoft.AspNetCore.Mvc;
using BookingApp.Models.Dtos;
using BookingApp.Interfaces;

namespace BookingApp.Controllers;

[ApiController]
[Route("api/[controller]")]
public class AuthController : ControllerBase
{
    private readonly IUserService _userService;
    private readonly IEmailService _emailService;

    public AuthController(IUserService userService, IEmailService emailService)
    {
        _userService = userService;
        _emailService = emailService;
    }
    [HttpPost("register")]
    public IActionResult Register([FromBody] RegisterUserDto dto)
    {
        if (!ModelState.IsValid)
            return BadRequest(ModelState);

        return Ok("Реєстрація успішна");
    }

    [HttpPost("login")]
    public IActionResult Login([FromBody] LoginUserDto dto)
    {
        if (!ModelState.IsValid)
            return BadRequest(ModelState);

        return Ok("Вхід виконано");
    }

    //--------------------------------------------------------
    // Запит на відправлення коду
    [HttpGet]
    public async Task<IActionResult> TestSendCode(string email)
    {
        if (string.IsNullOrEmpty(email))
            return Content("ввести пошту: ?email=test@example.com");

        await _userService.SendVerificationCodeAsync(email);
        return Content($"Код підтвердження надіслано на {email}");
    }


}