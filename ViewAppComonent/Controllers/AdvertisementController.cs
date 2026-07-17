using Microsoft.AspNetCore.Mvc;
using ViewAppComonent.Models;

namespace ViewAppComonent.Controllers;

public class AdvertisementController(IAdvertisementRepository adRepository) : Controller
{
    private readonly IAdvertisementRepository _adRepository = adRepository;
    public IActionResult Index()
    {
        List<Advertisement> ads = _adRepository.GetAll();
        return View(ads);
    }

    [HttpGet]
    public IActionResult Create() => View();

    [HttpPost]
    public IActionResult Add(Advertisement ad)
    {
        if (ModelState.IsValid)
            _adRepository.Add(ad);

        return View();
    }

    [HttpGet]
    public IActionResult GetAll()
    {
        List<Advertisement> ads = _adRepository.GetAll();
        return View(ads);
    }

    [HttpDelete]
    public IActionResult Delete(Advertisement ad)
    {
        if (ModelState.IsValid)
            _adRepository.Delete(ad);

        return View();
    }
}
