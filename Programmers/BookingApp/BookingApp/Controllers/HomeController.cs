using System.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using BookingApp.Models;
using BookingApp.Models.ViewModels;
using Microsoft.AspNetCore.Authorization;

namespace BookingApp.Controllers;
[Authorize]
public class HomeController : Controller
{
    private readonly ILogger<HomeController> _logger;

    public HomeController(ILogger<HomeController> logger)
    {
        _logger = logger;
    }

    public IActionResult Index()
    {
        Console.WriteLine($"IsAuthenticated: {User.Identity.IsAuthenticated}");
        Console.WriteLine($"User: {User.Identity.Name}");

        foreach (var claim in User.Claims)
        {
            Console.WriteLine($"CLAIM: {claim.Type} - {claim.Value}");
        }

        return View();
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
