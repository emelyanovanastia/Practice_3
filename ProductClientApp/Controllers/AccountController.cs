using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using ProductClientApp.Models;
using System.Net;
using System.Security.Claims;

namespace ProductClientApp.Controllers
{
    public class AccountController : Controller
    {
        public record LoginResult(string Username, string Role);

        private readonly IHttpClientFactory _httpClientFactory;

        public AccountController(IHttpClientFactory httpClientFactory)
        {
            _httpClientFactory = httpClientFactory;
        }


        [AllowAnonymous]
        [HttpGet]
        public IActionResult Register()
        {
            return View();
        }

        [AllowAnonymous]
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Register(LoginViewModel model)
        {
            if (!ModelState.IsValid)
                return View(model);

            var client = _httpClientFactory.CreateClient("CatalogApi");
            var response = await client.PostAsJsonAsync("api/auth/register", model);

            if (response.IsSuccessStatusCode)
                return RedirectToAction(nameof(Login));

            ModelState.AddModelError(string.Empty,
                response.StatusCode == System.Net.HttpStatusCode.Conflict
                    ? "Этот логин уже занят."
                    : "Не удалось зарегистрироваться.");

            return View(model);
        }

        [AllowAnonymous]
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Login(LoginViewModel model)
        {
            if (!ModelState.IsValid)
                return View(model);

            var client = _httpClientFactory.CreateClient("CatalogApi");
            var response = await client.PostAsJsonAsync("api/auth/login", model);

            if (!response.IsSuccessStatusCode)
            {
                var message = response.StatusCode == HttpStatusCode.Unauthorized
                    ? "Неверный логин или пароль."
                    : "Сервис входа вернул ошибку.";

                ModelState.AddModelError(string.Empty, message);
                return View(model);
            }

            var user = await response.Content.ReadFromJsonAsync<LoginResult>();

            if (user is null)
                return StatusCode(502);

            await Authenticate(user.Username, user.Role);
            return RedirectToAction("Index", "Products");
        }


        [Authorize]
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Logout()
        {
            await HttpContext.SignOutAsync("CatalogCookie");
            return RedirectToAction(nameof(Login));
        }

        //public async Task<IActionResult> Logout()
        //{
        //    await HttpContext.SignOutAsync();
        //    return RedirectToAction("Index", "Products");
        //}



        private async Task Authenticate(string userName, string role)
        {
            var claims = new[]
            {
        new Claim(ClaimTypes.Name, userName),
        new Claim(ClaimTypes.Role, role)
        };  

            const string scheme = "CatalogCookie";
            var identity = new ClaimsIdentity(claims, scheme);
            await HttpContext.SignInAsync(scheme, new ClaimsPrincipal(identity));
        }

        [HttpGet]
        public IActionResult Login()
        {
            return View();
        }

    }


}
