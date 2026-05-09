using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;
using OnlineBankingMvcFilters.Services;

namespace OnlineBankingMvcFilters.Filters
{
    public class BankingAuthenticationFilter : IAsyncAuthorizationFilter
    {
        private readonly IAuthService _authService;
        private readonly IAppLogger _logger;

        public BankingAuthenticationFilter(IAuthService authService, IAppLogger logger)
        {
            _authService = authService;
            _logger = logger;
        }

        public Task OnAuthorizationAsync(AuthorizationFilterContext context)
        {
            if (!_authService.IsLoggedIn())
            {
                string url = context.HttpContext.Request.Path;

                _logger.LogInfo($"Unauthenticated access attempt | URL: {url}");

                context.Result = new RedirectToActionResult("Login", "Account", null);
            }

            return Task.CompletedTask;
        }
    }
}
