using APP.Authentication.Models;
using APP.Authentication.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
namespace MVC.Controllers
{
    public class AuthController : Controller
    {
        private readonly IAuthService _authService;
        public AuthController(IAuthService authService) { _authService = authService; }
        [AllowAnonymous, HttpGet, Route("~/Login")]
        public IActionResult Login() => View();
        [AllowAnonymous, HttpPost, ValidateAntiForgeryToken, Route("~/Login")]
        public async Task<IActionResult> Login(LoginRequest request)
        {
            if (ModelState.IsValid)
            {
                var response = await _authService.LoginAsync(request);
                if (response.IsSuccessful) return RedirectToAction("Index", "Home");
                ModelState.AddModelError("", response.Message);
            }
            return View(request);
        }
        [AllowAnonymous, HttpGet, Route("~/Register")]
        public IActionResult Register() => View();
        [AllowAnonymous, HttpPost, ValidateAntiForgeryToken, Route("~/Register")]
        public async Task<IActionResult> Register(RegisterRequest request)
        {
            if (ModelState.IsValid)
            {
                var response = await _authService.RegisterAsync(request);
                if (response.IsSuccessful) return RedirectToAction(nameof(Login));
                ModelState.AddModelError("", response.Message);
            }
            return View(request);
        }
        [Authorize, HttpPost, ValidateAntiForgeryToken, Route("~/Logout")]
        public async Task<IActionResult> Logout()
        {
            await _authService.LogoutAsync();
            return RedirectToAction(nameof(Login));
        }
    }
}
