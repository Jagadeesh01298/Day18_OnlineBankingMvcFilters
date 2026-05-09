using Microsoft.AspNetCore.Mvc;
using OnlineBankingMvcFilters.Filters;
using OnlineBankingMvcFilters.Models;
using OnlineBankingMvcFilters.Services;

namespace OnlineBankingMvcFilters.Controllers
{
    [ServiceFilter(typeof(BankingAuthenticationFilter))]
    public class BankingController : Controller
    {
        private readonly IBankingService _bankingService;
        private readonly IAuthService _authService;
        private readonly IAppLogger _logger;

        public BankingController(
            IBankingService bankingService,
            IAuthService authService,
            IAppLogger logger)
        {
            _bankingService = bankingService;
            _authService = authService;
            _logger = logger;
        }

        public IActionResult Dashboard()
        {
            ViewBag.Username = _authService.GetUsername();
            return View();
        }

        public IActionResult Accounts()
        {
            int userId = _authService.GetUserId() ?? 0;

            List<BankAccount> accounts = _bankingService.GetAccountsByUserId(userId);

            return View(accounts);
        }

        public IActionResult Transactions()
        {
            int userId = _authService.GetUserId() ?? 0;

            List<BankTransaction> transactions = _bankingService.GetTransactionsByUserId(userId);

            return View(transactions);
        }

        [HttpGet]
        public IActionResult Transfer()
        {
            return View();
        }

        [HttpPost]
        public IActionResult Transfer(TransferViewModel model)
        {
            if (!ModelState.IsValid)
            {
                return View(model);
            }

            int userId = _authService.GetUserId() ?? 0;

            bool isSuccess = _bankingService.TransferMoney(
                userId,
                model.FromAccountNumber,
                model.ToAccountNumber,
                model.Amount);

            if (!isSuccess)
            {
                ModelState.AddModelError("", "Transfer failed. Please check account numbers or balance.");
                return View(model);
            }

            _logger.LogInfo(
                $"Money transferred | UserId: {userId} | From: {model.FromAccountNumber} | To: {model.ToAccountNumber} | Amount: {model.Amount}");

            TempData["Success"] = "Money transferred successfully.";

            return RedirectToAction("Transactions");
        }

        public IActionResult TestError()
        {
            throw new Exception("This is a test exception from BankingController.");
        }
    }
}
