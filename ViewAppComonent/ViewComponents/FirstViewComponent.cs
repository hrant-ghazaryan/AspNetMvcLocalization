using Microsoft.AspNetCore.Mvc;
using ViewAppComonent.Models;

namespace ViewAppComonent.ViewComponents;

public class FirstViewComponent(IAdvertisementRepository adRepository)
{
    private readonly IAdvertisementRepository _adRepository = adRepository;

    public string Invoke()
        => $"Total number of advertisements: {_adRepository.Advertisements.Count}";
}
