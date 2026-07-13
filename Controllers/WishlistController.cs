using GameDeals.Services;
using GameDeals.ViewModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace GameDeals.Controllers;

[Authorize]
public class WishlistController : Controller
{
    private readonly WishlistService _wishlistService;
    private readonly AuthenticationService _authenticationService;

    public WishlistController(
        WishlistService wishlistService,
        AuthenticationService authenticationService)
    {
        _wishlistService = wishlistService;
        _authenticationService = authenticationService;
    }

    public async Task<IActionResult> Index()
    {
        var userIdResult = GetAuthenticatedUserId();
        if (userIdResult.Result is not null)
        {
            return userIdResult.Result;
        }

        var viewModel = await _wishlistService.GetUserWishlistAsync(userIdResult.UserId!.Value);

        viewModel.SuccessMessage = TempData["SuccessMessage"] as string;
        viewModel.ErrorMessage = TempData["ErrorMessage"] as string;

        return View(viewModel);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    [Authorize]
    public async Task<IActionResult> Add(AddToWishlistViewModel? model)
    {
        var userIdResult = GetAuthenticatedUserId();
        if (userIdResult.Result is not null)
        {
            return userIdResult.Result;
        }

        if (model is null || !ModelState.IsValid)
        {
            TempData["ErrorMessage"] = "Datos del juego incompletos. No se pudo agregar a la wishlist.";
            return Redirect(Request.Headers.Referer.ToString() is { Length: > 0 } referer && Url.IsLocalUrl(referer)
                ? referer
                : "/");
        }

        var result = await _wishlistService.AddGameAsync(userIdResult.UserId!.Value, model);

        if (result.Success)
        {
            TempData["SuccessMessage"] = result.Message;
        }
        else
        {
            TempData["ErrorMessage"] = result.Message;
        }

        if (!string.IsNullOrEmpty(model.ReturnUrl) && Url.IsLocalUrl(model.ReturnUrl))
        {
            return Redirect(model.ReturnUrl);
        }

        return RedirectToAction(nameof(Index));
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    [Authorize]
    public async Task<IActionResult> Remove(int id)
    {
        var userIdResult = GetAuthenticatedUserId();
        if (userIdResult.Result is not null)
        {
            return userIdResult.Result;
        }

        var result = await _wishlistService.RemoveGameAsync(userIdResult.UserId!.Value, id);

        if (!result.Success)
        {
            TempData["ErrorMessage"] = result.ErrorMessage;
        }
        else
        {
            TempData["SuccessMessage"] = "Juego eliminado de tu wishlist.";
        }

        return RedirectToAction(nameof(Index));
    }

    private (int? UserId, IActionResult? Result) GetAuthenticatedUserId()
    {
        var userId = _authenticationService.GetCurrentUserId();

        if (userId is null)
        {
            return (null, Challenge());
        }

        return (userId, null);
    }
}
