using Microsoft.AspNetCore.Mvc;
using BookingApp.Models.Dtos;
using BookingApp.Interfaces;
using BookingApp.Services;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Identity;
using System.IdentityModel.Tokens.Jwt;
using BookingApp.Models.Entities;
using System.Security.Claims;

namespace BookingApp.Controllers;

//[ApiController]
//[Route("api/[controller]")]
public class AuthController : Controller
{
    private readonly IUserService _userService;
    private readonly IEmailService _emailService;
    private readonly IConfiguration _config;
    private readonly UserManager<ApplicationUser> _userManager;
    private readonly IWebHostEnvironment _env;

    public AuthController(
        IUserService userService,
        IEmailService emailService,
        IConfiguration config,
        UserManager<ApplicationUser> userManager,
        IWebHostEnvironment env)
    {
        _userService = userService;
        _emailService = emailService;
        _config = config;
        _userManager = userManager;
        _env = env;
    }

    [HttpGet]
    public IActionResult RegisterHost()
    {
        return View();
    }

    [HttpPost]
    public async Task<IActionResult> RegisterHost(RegisterUserDto dto)
    {
        if (!ModelState.IsValid)
            return View(dto);

        try
        {
            var tokens = await _userService.RegisterHostAsync(dto);
            return RedirectToAction("Index", "Home");
        }
        catch (Exception ex)
        {
            ModelState.AddModelError("", ex.Message);
            return View(dto);
        }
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
            var user = await _userManager.FindByEmailAsync(dto.Email);

            var identity = new ClaimsIdentity(new[]
            {
                new Claim(ClaimTypes.NameIdentifier, user.Id.ToString()),
                new Claim(ClaimTypes.Name, user.Email)
            }, CookieAuthenticationDefaults.AuthenticationScheme);

            await HttpContext.SignInAsync(
                CookieAuthenticationDefaults.AuthenticationScheme,
                new ClaimsPrincipal(identity),
                new AuthenticationProperties
                {
                    IsPersistent = true,
                    ExpiresUtc = tokens.ExpiresAt
                });

            SetTokensToResponse(tokens);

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

            var handler = new JwtSecurityTokenHandler();
            var jwt = handler.ReadJwtToken(tokens.AccessToken);
            var email = jwt.Claims.FirstOrDefault(c => c.Type == JwtRegisteredClaimNames.Email)?.Value;
            var userId = jwt.Claims.FirstOrDefault(c => c.Type == JwtRegisteredClaimNames.Sub)?.Value;

            var identity = new ClaimsIdentity(new[]
            {
                new Claim(ClaimTypes.NameIdentifier, userId ?? ""),
                new Claim(ClaimTypes.Name, email ?? "")
            }, CookieAuthenticationDefaults.AuthenticationScheme);

            await HttpContext.SignInAsync(
                CookieAuthenticationDefaults.AuthenticationScheme,
                new ClaimsPrincipal(identity),
                new AuthenticationProperties
                {
                    IsPersistent = true,
                    ExpiresUtc = tokens.ExpiresAt
                });

            _userService.SetTokens(Response, tokens, _env);
            return RedirectToAction("Index", "Home");
        }
        catch (Exception ex)
        {
            ModelState.AddModelError("Password", ex.Message);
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
    [HttpGet]
    public IActionResult ResetPassword()
    {
        var email =  TempData["ResetEmail"] as string;
        if (string.IsNullOrEmpty(email))
            return RedirectToAction("ForgotPassword");

        var model = new ResetPasswordDto { Email = email };
        return View(model);
    }

    [HttpPost]
    public async Task<IActionResult> ResetPassword(ResetPasswordDto dto)
    {
        if (!ModelState.IsValid)
            return View(dto);

        try
        {
            await _userService.ResetPasswordAsync(dto);
            TempData["ResetEmail"] = dto.Email;
            TempData["ResetPassword"] = dto.Password;
            return RedirectToAction("LoginAfterResetPsw");
        }
        catch (Exception ex)
        {
            ModelState.AddModelError(string.Empty, ex.Message);
            return View(dto);
        }
    }
    [HttpGet]
    public async Task<IActionResult> LoginAfterResetPsw()
    {
        return View();
    }
    [HttpGet]
    public IActionResult GoogleLogin()
    {
        var redirectUri = _config["GoogleOAuth:RedirectUri"];
        var clientId = _config["GoogleOAuth:ClientId"];

        var url = $"https://accounts.google.com/o/oauth2/v2/auth?" +
                  $"client_id={clientId}&" +
                  $"redirect_uri={redirectUri}&" +
                  $"response_type=code&" +
                  $"scope=email%20profile&" +
                  $"access_type=offline&" +
                  $"prompt=consent";

        return Redirect(url);
    }

    [HttpGet]
    public async Task<IActionResult> GoogleCallback([FromQuery] string code, [FromServices] IGoogleAuthService googleOAuthService, [FromServices] IUserService userService, [FromServices] UserManager<ApplicationUser> userManager)
    {
        if (string.IsNullOrEmpty(code))
            return BadRequest("Code is missing");

        var tokens = await googleOAuthService.ExternalLoginAsync(code);

        var handler = new JwtSecurityTokenHandler();
        var jwt = handler.ReadJwtToken(tokens.AccessToken);
        var email = jwt.Claims.FirstOrDefault(c => c.Type == JwtRegisteredClaimNames.Email)?.Value;

        var user = await userManager.FindByEmailAsync(email);

        var identity = new ClaimsIdentity(new[]
        {
            new Claim(ClaimTypes.NameIdentifier, user.Id.ToString()),
            new Claim(ClaimTypes.Name, user.Email)
        }, CookieAuthenticationDefaults.AuthenticationScheme);

        await HttpContext.SignInAsync(
            CookieAuthenticationDefaults.AuthenticationScheme,
            new ClaimsPrincipal(identity),
            new AuthenticationProperties
            {
                IsPersistent = true,
                ExpiresUtc = tokens.ExpiresAt
            });

        _userService.SetTokens(Response, tokens, _env);

        return RedirectToAction("Index", "Home"); 
    }
    private void SetTokensToResponse(AuthResultDto tokens)
    {
        bool secure = true; // !_env.IsDevelopment();

        Response.Cookies.Append("access_token", tokens.AccessToken, new CookieOptions
        {
            HttpOnly = true,
            Secure = secure,
            SameSite = SameSiteMode.Lax, 
            Expires = tokens.ExpiresAt
        });

        Response.Cookies.Append("refresh_token", tokens.RefreshToken, new CookieOptions
        {
            HttpOnly = true,
            Secure = secure,
            SameSite = SameSiteMode.Lax,
            Expires = DateTime.UtcNow.AddDays(7)
        });
    }
}