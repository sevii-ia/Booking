using System.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using BookingApp.Models.ViewModels;
using BookingApp.Services;
using BookingApp.Interfaces;
using Microsoft.AspNetCore.Identity;
using BookingApp.Models.Entities;
using System.Linq;

namespace BookingApp.Controllers;

public class HomeController : Controller
{
    private readonly ILogger<HomeController> _logger;
    private readonly SearchService _searchService;
    private readonly IFavoriteService _favoriteService;
    private readonly UserManager<ApplicationUser> _userManager;

    public HomeController(ILogger<HomeController> logger, SearchService searchService, IFavoriteService favoriteService,
            UserManager<ApplicationUser> userManager)
    {
        _logger = logger;
        _searchService = searchService;
        _favoriteService = favoriteService;
        _userManager = userManager;
    }

    public IActionResult CarRental()
    {
        ViewData["Title"] = "Оренда авто";
        return View("Placeholder");
    }

    public IActionResult Flights()
    {
        ViewData["Title"] = "Переліт";
        return View("Placeholder");
    }

    public IActionResult Leisure()
    {
        ViewData["Title"] = "Дозвілля";
        return View("Placeholder");
    }

    public IActionResult AirportTaxi()
    {
        ViewData["Title"] = "Таксі з/до аеропорту";
        return View("Placeholder");
    }

    // Зверни увагу: async, повертаємо HomeIndexViewModel
    public async Task<IActionResult> Index()
    {
        _logger.LogInformation($"IsAuthenticated: {User.Identity.IsAuthenticated}");
        _logger.LogInformation($"User: {User.Identity.Name}");
        foreach (var claim in User.Claims)
        {
            _logger.LogInformation($"CLAIM: {claim.Type} - {claim.Value}");
        }

        var model = new HomeIndexViewModel();

        try
        {
            // "Бронювання будиночків" — топ об'єктів за рейтингом
            model.TopCottages = await _searchService.GetTopRatedListingsAsync(6);
            if (User.Identity.IsAuthenticated)
            {
                var user = await _userManager.GetUserAsync(User);
                var favorites = await _favoriteService.GetUserFavoritesAsync(user.Id);

                foreach (var cottage in model.TopCottages)
                {
                    cottage.IsFavorite = favorites.Contains(cottage.Id);
                }
            }

            // Можна наповнити інші блоки — наприклад популярні об'єкти
            model.PopularListings = await _searchService.GetTopRatedListingsAsync(8);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Failed to load home page data");
        }

        return View(model);
    }

    [HttpGet]
    public async Task<IActionResult> GetCities(string query)
    {
        var result = await _searchService.GetCitiesAsync(query);
        return Json(result);
    }

    [HttpPost]
    public async Task<IActionResult> Search([FromBody] BookingApp.Models.ViewModels.SearchViewModel model)
    {
        try
        {
            if (Request.Body.CanSeek)
            {
                Request.Body.Seek(0, SeekOrigin.Begin);
                using (var reader = new StreamReader(Request.Body, System.Text.Encoding.UTF8, true, 1024, true))
                {
                    var body = await reader.ReadToEndAsync();
                    _logger.LogInformation($"Raw request body: {body}");
                    Request.Body.Seek(0, SeekOrigin.Begin);
                }
            }
            else
            {
                _logger.LogWarning("Request body cannot be seeked, unable to read raw body.");
            }
        }
        catch (Exception ex)
        {
            _logger.LogWarning($"Failed to read request body: {ex.Message}");
        }

        if (!ModelState.IsValid)
        {
            _logger.LogWarning("Invalid model state for Search");
            foreach (var error in ModelState.Values.SelectMany(v => v.Errors))
            {
                _logger.LogWarning($"ModelState error: {error.ErrorMessage}");
            }
            return Json(new { success = false, message = "Invalid search parameters" });
        }

        _logger.LogInformation($"Received SearchViewModel: Destination={model.Destination ?? "null"}, AllowsPets={model.AllowsPets}, AdultsCount={model.AdultsCount}, CheckInDate={model.CheckInDate}, CheckOutDate={model.CheckOutDate}, Page={model.Page}, PageSize={model.PageSize}");

        var result = await _searchService.SearchAsync(model);
        return Json(result);
    }

    public IActionResult Privacy()
    {
        return View();
    }

    [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
    public IActionResult Error()
    {
        return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
    }
}
