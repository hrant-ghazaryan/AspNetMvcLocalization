namespace ViewAppComonent.Models;

public class AdvertisementRepository : IAdvertisementRepository
{
    private List<Advertisement> Ads = new List<Advertisement>
    {
        new Advertisement{
            Title = "Ad 1",
            Notation = "This is the first advertisement",
            Price = 100.0m },
        new Advertisement{
            Title = "Ad 2",
            Notation = "This is the second advertisement",
            Price = 200.0m },
        new Advertisement{
            Title = "Ad 3",
            Notation = "This is" },
        new Advertisement{
            Title = "Ad 4",
            Notation = "This is the fourth advertisement",
            Price = 400.0m },
        new Advertisement{
            Title = "Ad 5",
            Notation = "This is the fifth advertisement",
            Price = 500.0m },
        new Advertisement{
            Title = "Ad 6",
            Notation = "This is 6th advertisement" }
    };
    public List<Advertisement> Advertisements => Ads;

    public void Add(Advertisement ad)
        => Ads.Add(ad);

    public void Delete(Advertisement ad)
        => Ads.Remove(ad);

    public List<Advertisement> GetAll()
        => Ads;
}
