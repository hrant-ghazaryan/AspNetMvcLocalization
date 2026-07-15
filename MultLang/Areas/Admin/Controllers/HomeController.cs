using Microsoft.AspNetCore.Mvc;
using MultLang.Areas.Admin.Models;

namespace MultLang.Areas.Admin.Controllers;

[Area("Admin")]
public class HomeController : Controller
{
    private Car[] data =
    {
        new Car{ Name = "Toyota Camry" , Price = 22500 },
        new Car{ Name = "Mercedes", Price = 15000 },
        new Car{ Name = "Audi" , Price = 40000 },
        new Car{ Name = "Changan", Price = 20000 },
        new Car{ Name = "Chevrolet" , Price = 10000}
    };

    public IActionResult Index()
    {
        return View(data);
    }
}