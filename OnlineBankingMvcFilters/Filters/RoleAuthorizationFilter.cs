using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;
using OnlineBankingMvcFilters.Services;

namespace OnlineBankingMvcFilters.Filters
{
    public class RoleAuthorizationFilter : IAsyncAuthorizationFilter
    {
        private readonly IAuthService _authService;
        private readonly IAppLogger _logger;

        public RoleAuthorizationFilter(IAuthService authService, IAppLogger logger)
        {
            _authService = authService;
            _logger = logger;
        }

        public Task OnAuthorizationAsync(AuthorizationFilterContext context)
        {
            string? role = _authService.GetRole();

            if (role != "Admin")
            {
                string? username = _authService.GetUsername();

                _logger.LogInfo($"Unauthorized role access attempt | User: {username} | Required Role: Admin");

                context.Result = new RedirectToActionResult("AccessDenied", "Account", null);
            }

            return Task.CompletedTask;
        }
    }
}
