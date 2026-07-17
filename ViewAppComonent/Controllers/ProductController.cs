using Microsoft.AspNetCore.Mvc;
using ViewAppComonent.Models;

namespace ViewAppComonent.Controllers;

public class ProductController(IProductRepository productRepository) : Controller
{
    private readonly IProductRepository _productRepository = productRepository;
    public IActionResult Index()
    {
        List<Product> products = _productRepository.GetAll();
        return View(products);
    }
    [HttpGet]
    public IActionResult Create() => View();

    [HttpPost]
    public IActionResult Add(Product product)
    {
        if (ModelState.IsValid)
            _productRepository.Add(product);

        return View();
    }

    [HttpGet]
    public IActionResult GetAll()
    {
        List<Product> products = _productRepository.GetAll();
        return View(products);
    }

    [HttpDelete]
    public IActionResult Delete(Product product)
    {
        if (ModelState.IsValid)
            _productRepository.Delete(product);

        return View();
    }
}
