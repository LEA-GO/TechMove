using System.Security.Claims;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Mvc;
using TechMove.GLMS.Shared.DTOs;
using TechMove.GLMS.Web.Services.Api;
using TechMove.GLMS.Web.ViewModels;

namespace TechMove.GLMS.Web.Controllers
{
    public class AccountController : Controller
    {
        private readonly IAuthApiService _authApi;

        public AccountController(IAuthApiService authApi)
        {
            _authApi = authApi;
        }

        [HttpGet]
        public IActionResult Login(string? returnUrl = null)
        {
            return View(new LoginViewModel { ReturnUrl = returnUrl });
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Login(LoginViewModel vm, CancellationToken cancellationToken)
        {
            if (!ModelState.IsValid) return View(vm);

            try
            {
                var result = await _authApi.LoginAsync(new LoginRequestDto
                {
                    Username = vm.Username,
                    Password = vm.Password
                }, cancellationToken);

                if (result == null)
                {
                    ModelState.AddModelError(string.Empty, "Invalid username or password.");
                    return View(vm);
                }

                HttpContext.Session.SetString(ApiTokenHandler.TokenSessionKey, result.Token);

                var claims = new List<Claim>
                {
                    new(ClaimTypes.Name, result.Username),
                    new(ClaimTypes.Role, result.Role)
                };
                var identity = new ClaimsIdentity(claims, CookieAuthenticationDefaults.AuthenticationScheme);
                var principal = new ClaimsPrincipal(identity);

                await HttpContext.SignInAsync(
                    CookieAuthenticationDefaults.AuthenticationScheme,
                    principal,
                    new AuthenticationProperties
                    {
                        ExpiresUtc = result.ExpiresAt,
                        IsPersistent = false
                    });

                TempData["Success"] = $"Welcome back, {result.Username}.";

                if (!string.IsNullOrWhiteSpace(vm.ReturnUrl) && Url.IsLocalUrl(vm.ReturnUrl))
                    return Redirect(vm.ReturnUrl);

                return RedirectToAction("Index", "Contracts");
            }
            catch (ApiException ex)
            {
                ModelState.AddModelError(string.Empty, ex.Message);
                return View(vm);
            }
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Logout()
        {
            HttpContext.Session.Remove(ApiTokenHandler.TokenSessionKey);
            await HttpContext.SignOutAsync(CookieAuthenticationDefaults.AuthenticationScheme);
            return RedirectToAction("Login");
        }
    }
}
