namespace ViewAppComonent.Models;

public interface IAdvertisementRepository
{
    public List<Advertisement> Advertisements { get; }
    public List<Advertisement> GetAll();
    public void Add(Advertisement ad);
    public void Delete(Advertisement ad);
}
