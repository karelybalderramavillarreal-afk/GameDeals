using GameDeals.Services;
using GameDeals.ViewModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace GameDeals.Controllers;

[Authorize]
public class ProfileController : Controller
{
    private readonly UserService _userService;
    private readonly AuthenticationService _authenticationService;

    public ProfileController(
        UserService userService,
        AuthenticationService authenticationService)
    {
        _userService = userService;
        _authenticationService = authenticationService;
    }

    public async Task<IActionResult> Index()
    {
        var userIdResult = GetAuthenticatedUserId();
        if (userIdResult.Result is not null)
        {
            return userIdResult.Result;
        }

        var profile = await _userService.GetProfileAsync(userIdResult.UserId!.Value);

        if (profile is null)
        {
            return NotFound();
        }

        profile.SuccessMessage = TempData["SuccessMessage"] as string;
        profile.ErrorMessage = TempData["ErrorMessage"] as string;

        return View(profile);
    }

    [HttpGet]
    public async Task<IActionResult> Edit()
    {
        var userIdResult = GetAuthenticatedUserId();
        if (userIdResult.Result is not null)
        {
            return userIdResult.Result;
        }

        var model = await _userService.GetEditProfileAsync(userIdResult.UserId!.Value);

        if (model is null)
        {
            return NotFound();
        }

        return View(model);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(EditProfileViewModel model)
    {
        var userIdResult = GetAuthenticatedUserId();
        if (userIdResult.Result is not null)
        {
            return userIdResult.Result;
        }

        if (!ModelState.IsValid)
        {
            return View(model);
        }

        var result = await _userService.UpdateProfileAsync(userIdResult.UserId!.Value, model);

        if (!result.Success)
        {
            ModelState.AddModelError(string.Empty, result.ErrorMessage!);
            return View(model);
        }

        await _authenticationService.SignInAsync(result.User!);
        TempData["SuccessMessage"] = "Perfil actualizado correctamente.";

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
