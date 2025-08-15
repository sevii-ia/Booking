using System.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using BookingApp.Models.ViewModels;
using BookingApp.Services;

namespace BookingApp.Controllers;

public class HomeController : Controller
{
    private readonly ILogger<HomeController> _logger;
    private readonly SearchService _searchService;

    public HomeController(ILogger<HomeController> logger, SearchService searchService)
    {
        _logger = logger;
        _searchService = searchService;
    }

    public IActionResult Index()
    {
        _logger.LogInformation($"IsAuthenticated: {User.Identity.IsAuthenticated}");
        _logger.LogInformation($"User: {User.Identity.Name}");
        foreach (var claim in User.Claims)
        {
            _logger.LogInformation($"CLAIM: {claim.Type} - {claim.Value}");
        }

        return View();
    }

    [HttpGet]
    public async Task<IActionResult> GetCities(string query)
    {
        var result = await _searchService.GetCitiesAsync(query);
        return Json(result);
    }

    [HttpPost]
    public async Task<IActionResult> Search([FromBody] SearchViewModel model)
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