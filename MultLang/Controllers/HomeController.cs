using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Localization;
using MultLang.Models;
using System.Diagnostics;

namespace MultLang.Controllers;

public class HomeController(IStringLocalizer<HomeController> localizer, ILogger<HomeController> logger) : Controller
{
    private readonly IStringLocalizer<HomeController> _localizer = localizer;
    private readonly ILogger<HomeController> _logger = logger;

    private string[] data =
    {
        "Toyota Camry", "Mazerati"
    };

    public IActionResult Index()
    {
        return View(data);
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
