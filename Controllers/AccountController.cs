using CampusManagementSystem.Models;
using CampusManagementSystem.ViewModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;

namespace CampusManagementSystem.Controllers;

public class AccountController(UserManager<ApplicationUser> userManager, SignInManager<ApplicationUser> signInManager, ILogger<AccountController> logger) : Controller
{
    [AllowAnonymous] public IActionResult Login() => View(new LoginViewModel());

    [HttpPost, AllowAnonymous, ValidateAntiForgeryToken]
    public async Task<IActionResult> Login(LoginViewModel model, string? returnUrl = null)
    {
        if (!ModelState.IsValid) return View(model);
        var result = await signInManager.PasswordSignInAsync(model.Email, model.Password, model.RememberMe, lockoutOnFailure: true);
        if (result.Succeeded) return LocalRedirect(returnUrl ?? Url.Action("Index", "Home")!);
        ModelState.AddModelError(string.Empty, result.IsLockedOut ? "Тым көп әрекет жасалды. Кейінірек қайталаңыз." : "Электрондық пошта немесе құпия сөз қате.");
        return View(model);
    }

    [AllowAnonymous] public IActionResult Register() => View(new RegisterViewModel());

    [HttpPost, AllowAnonymous, ValidateAntiForgeryToken]
    public async Task<IActionResult> Register(RegisterViewModel model)
    {
        if (!ModelState.IsValid) return View(model);
        // Account stays locked until its role is assigned successfully. This prevents a
        // partially registered account from signing in if cleanup also fails.
        var user = new ApplicationUser
        {
            UserName = model.Email,
            Email = model.Email,
            DisplayName = model.DisplayName,
            LockoutEnabled = true,
            LockoutEnd = DateTimeOffset.MaxValue
        };
        var createResult = await userManager.CreateAsync(user, model.Password);
        if (!createResult.Succeeded) { AddErrors(createResult); return View(model); }
        var roleResult = await userManager.AddToRoleAsync(user, "Student");
        if (!roleResult.Succeeded)
        {
            await CleanupFailedRegistrationAsync(user);
            logger.LogError("Student рөлін тағайындау сәтсіз: {Errors}", string.Join(", ", roleResult.Errors.Select(e => e.Code)));
            ModelState.AddModelError(string.Empty, "Тіркелу аяқталмады. Кейінірек қайталап көріңіз.");
            return View(model);
        }

        var unlockResult = await userManager.SetLockoutEndDateAsync(user, null);
        if (!unlockResult.Succeeded)
        {
            await CleanupFailedRegistrationAsync(user);
            logger.LogError("Тіркелген аккаунтты белсендіру сәтсіз: {Errors}",
                string.Join(", ", unlockResult.Errors.Select(e => e.Code)));
            ModelState.AddModelError(string.Empty, "Тіркелу аяқталмады. Кейінірек қайталап көріңіз.");
            return View(model);
        }
        await signInManager.SignInAsync(user, false);
        TempData["Success"] = "Тіркелу сәтті аяқталды.";
        return RedirectToAction("Index", "Home");
    }

    [HttpPost, Authorize, ValidateAntiForgeryToken]
    public async Task<IActionResult> Logout() { await signInManager.SignOutAsync(); return RedirectToAction("Index", "Home"); }
    [Authorize]
    public async Task<IActionResult> Profile()
    {
        var user = await userManager.GetUserAsync(User);
        return user is null ? Challenge() : View(user);
    }
    public IActionResult AccessDenied() => View();
    private void AddErrors(IdentityResult result) { foreach (var error in result.Errors) ModelState.AddModelError(string.Empty, error.Description); }

    private async Task CleanupFailedRegistrationAsync(ApplicationUser user)
    {
        var deleteResult = await userManager.DeleteAsync(user);
        if (!deleteResult.Succeeded)
            logger.LogCritical("Жартылай құрылған, бұғатталған пайдаланушыны жою сәтсіз: {UserId}; {Errors}",
                user.Id, string.Join(", ", deleteResult.Errors.Select(e => e.Code)));
    }
}
