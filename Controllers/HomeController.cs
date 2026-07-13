using GameDeals.Services;
using GameDeals.ViewModels;
using Microsoft.AspNetCore.Mvc;

namespace GameDeals.Controllers;

public class HomeController : Controller
{
    private readonly CheapSharkService _cheapSharkService;

    public HomeController(CheapSharkService cheapSharkService)
    {
        _cheapSharkService = cheapSharkService;
    }

    public async Task<IActionResult> Index()
    {
        var viewModel = await _cheapSharkService.GetHomeViewModelAsync();
        return View(viewModel);
    }

    public IActionResult Privacy()
    {
        return View();
    }

    [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
    public IActionResult Error()
    {
        return View(new Models.ErrorViewModel { RequestId = System.Diagnostics.Activity.Current?.Id ?? HttpContext.TraceIdentifier });
    }
}
