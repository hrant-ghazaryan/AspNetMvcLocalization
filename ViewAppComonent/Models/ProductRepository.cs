namespace ViewAppComonent.Models;

public class ProductRepository : IProductRepository
{
    private List<Product> _products = new List<Product>
    {
        new Product{ Name = "Dell", Price = 1000 },
        new Product{ Name = "Asus", Price = 900},
        new Product{ Name = "Acer", Price = 800},
        new Product{ Name = "HP", Price = 700},
        new Product{ Name = "Lenovo", Price = 600},
        new Product{ Name = "Apple", Price = 2000},
        new Product{ Name = "Samsung", Price = 1500},
        new Product{ Name = "Microsoft", Price = 1200},
        new Product{ Name = "Razer", Price = 1800},
        new Product{ Name = "MSI", Price = 1100},
        new Product{ Name = "LG", Price = 1300},
        new Product{ Name = "Toshiba", Price = 500},
        new Product{ Name = "Sony", Price = 1400},
        new Product{ Name = "Huawei", Price = 1600},
        new Product{ Name = "Xiaomi", Price = 1700},
        new Product{ Name = "OnePlus", Price = 1900},
        new Product{ Name = "Google", Price = 2100},
        new Product{ Name = "Amazon", Price = 2200},
        new Product{ Name = "Facebook", Price = 2300},
        new Product{ Name = "Twitter", Price = 2400},
    };

    public List<Product> Products => _products;
    public void Add(Product product)
        => _products.Add(product);
    public void Delete(Product product)
        => _products.Remove(product);
    public List<Product> GetAll()
        => _products;
}
