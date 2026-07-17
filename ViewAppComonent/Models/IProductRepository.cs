namespace ViewAppComonent.Models;

public interface IProductRepository
{
    public List<Product> Products { get; }
    public List<Product> GetAll();
    public void Add(Product product);
    public void Delete(Product product);
}
