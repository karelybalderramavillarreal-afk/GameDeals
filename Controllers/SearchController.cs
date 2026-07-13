using GameDeals.Services;
using Microsoft.AspNetCore.Mvc;

namespace GameDeals.Controllers;

public class SearchController : Controller
{
    private readonly SearchService _searchService;

    public SearchController(SearchService searchService)
    {
        _searchService = searchService;
    }

    [HttpGet]
    public async Task<IActionResult> Index(string? title)
    {
        var viewModel = await _searchService.SearchGamesAsync(title);
        return View(viewModel);
    }

    [HttpGet]
    public async Task<IActionResult> GameDetails(string id)
    {
        var viewModel = await _searchService.GetGameDetailsAsync(id);

        if (!viewModel.IsFound)
        {
            return View(viewModel);
        }

        return View(viewModel);
    }
}
