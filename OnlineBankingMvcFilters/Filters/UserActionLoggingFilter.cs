using Microsoft.AspNetCore.Mvc.Filters;
using OnlineBankingMvcFilters.Services;

namespace OnlineBankingMvcFilters.Filters
{
    public class UserActionLoggingFilter : IAsyncActionFilter
    {
        private readonly IAuthService _authService;
        private readonly IAppLogger _logger;

        public UserActionLoggingFilter(IAuthService authService, IAppLogger logger)
        {
            _authService = authService;
            _logger = logger;
        }

        public async Task OnActionExecutionAsync(
            ActionExecutingContext context,
            ActionExecutionDelegate next)
        {
            string? username = _authService.GetUsername() ?? "Guest";
            int? userId = _authService.GetUserId();

            string controller = context.RouteData.Values["controller"]?.ToString() ?? "Unknown";
            string action = context.RouteData.Values["action"]?.ToString() ?? "Unknown";
            string method = context.HttpContext.Request.Method;

            _logger.LogInfo(
                $"User Action Started | UserId: {userId} | Username: {username} | Controller: {controller} | Action: {action} | Method: {method} | Time: {DateTime.Now}");

            ActionExecutedContext executedContext = await next();

            int statusCode = executedContext.HttpContext.Response.StatusCode;

            _logger.LogInfo(
                $"User Action Completed | UserId: {userId} | Username: {username} | Controller: {controller} | Action: {action} | StatusCode: {statusCode}");
        }
    }
}
