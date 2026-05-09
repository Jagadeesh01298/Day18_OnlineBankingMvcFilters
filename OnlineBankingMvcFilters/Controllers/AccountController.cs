using Microsoft.AspNetCore.Mvc;
using OnlineBankingMvcFilters.Models;
using OnlineBankingMvcFilters.Services;

namespace OnlineBankingMvcFilters.Controllers
{
    public class AccountController : Controller
    {
        private readonly IBankingService _bankingService;
        private readonly IAppLogger _logger;

        public AccountController(IBankingService bankingService, IAppLogger logger)
        {
            _bankingService = bankingService;
            _logger = logger;
        }

        [HttpGet]
        public IActionResult Login()
        {
            return View();
        }

        [HttpPost]
        public IActionResult Login(LoginViewModel model)
        {
            if (!ModelState.IsValid)
            {
                return View(model);
            }

            UserInfo? user = _bankingService.ValidateUser(model.Username, model.Password);

            if (user == null)
            {
                ModelState.AddModelError("", "Invalid username or password.");
                return View(model);
            }

            HttpContext.Session.SetInt32("UserId", user.UserId);
            HttpContext.Session.SetString("Username", user.Username);
            HttpContext.Session.SetString("Role", user.Role);

            _logger.LogInfo($"User logged in | UserId: {user.UserId} | Username: {user.Username} | Role: {user.Role}");

            if (user.Role == "Admin")
            {
                return RedirectToAction("Index", "Admin");
            }

            return RedirectToAction("Dashboard", "Banking");
        }

        public IActionResult Logout()
        {
            string? username = HttpContext.Session.GetString("Username");

            _logger.LogInfo($"User logged out | Username: {username}");

            HttpContext.Session.Clear();

            return RedirectToAction("Login");
        }

        public IActionResult AccessDenied()
        {
            return View();
        }
    }
}
