using Microsoft.AspNetCore.Mvc;

public class HousingController : Controller
{
    public IActionResult Step1()
    {
        return View("RegisterHousingStep1");
    }
}