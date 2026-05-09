using Microsoft.AspNetCore.Mvc;
using OnlineBankingMvcFilters.Filters;
using OnlineBankingMvcFilters.Models;
using OnlineBankingMvcFilters.Services;

namespace OnlineBankingMvcFilters.Controllers
{
    [ServiceFilter(typeof(BankingAuthenticationFilter))]
    [ServiceFilter(typeof(RoleAuthorizationFilter))]
    public class AdminController : Controller
    {
        private readonly IBankingService _bankingService;

        public AdminController(IBankingService bankingService)
        {
            _bankingService = bankingService;
        }

        public IActionResult Index()
        {
            List<UserInfo> users = _bankingService.GetAllUsers();

            return View(users);
        }

        public IActionResult AllAccounts()
        {
            List<BankAccount> accounts = _bankingService.GetAllAccounts();

            return View(accounts);
        }
    }
}
