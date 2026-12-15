using Microsoft.AspNetCore.Mvc;
using OfficeQueue.DTOs;
using OfficeQueue.Services;
using OfficeQueue.Models.ViewModels;




namespace OfficeQueue.Controllers
{
    public class AccountController(IAuthService authService) : Controller
    {
        [HttpGet]
        public IActionResult Login(string? returnUrl = null)
        {
            if (User.Identity!.IsAuthenticated) return RedirectToAction("Index", "Home");

            return View(new LoginViewModel { ReturnUrl = returnUrl });

        }


        [HttpPost]
        [ValidateAntiForgeryToken]

        public async Task<IActionResult> Login(LoginViewModel model)
        {
            if (!ModelState.IsValid) return View(model);

            var result = await authService.LoginAsync(new LoginDto(model.UserName, model.Password));

            if (result == LoginResult.Success)
            {
                return Url.IsLocalUrl(model.ReturnUrl)
                    ? LocalRedirect(model.ReturnUrl)
                    :RedirectToAction("Index", "Home");
            }


            ModelState.AddModelError("", result == LoginResult.LockedOut
            ? "Too many wrong attempts. Try again in 15 minutes."
            : "The ID or password is incorrect.");
            return View(model);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Logout()
        {
            await authService.LogoutAsync();
            return RedirectToAction("Login");
        }

        public IActionResult AccessDenied() => View();
    }

}
    


