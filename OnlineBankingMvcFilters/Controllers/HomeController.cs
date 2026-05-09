using Microsoft.AspNetCore.Mvc;
using OnlineBankingMvcFilters.Models;
using System.Diagnostics;

namespace OnlineBankingMvcFilters.Controllers
{
    public class HomeController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }

        public IActionResult Error()
        {
            ErrorViewModel model = new ErrorViewModel
            {
                Message = "Something went wrong.",
                RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier
            };

            return View(model);
        }
    }
}
