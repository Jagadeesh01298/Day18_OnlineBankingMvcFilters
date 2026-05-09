using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;
using OnlineBankingMvcFilters.Models;
using OnlineBankingMvcFilters.Services;

namespace OnlineBankingMvcFilters.Filters
{
    public class GlobalExceptionFilter : IExceptionFilter
    {
        private readonly IAppLogger _logger;

        public GlobalExceptionFilter(IAppLogger logger)
        {
            _logger = logger;
        }

        public void OnException(ExceptionContext context)
        {
            _logger.LogError("Unhandled exception occurred in banking application.", context.Exception);

            ErrorViewModel errorModel = new ErrorViewModel
            {
                Message = "Something went wrong while processing your banking request. Please try again later.",
                RequestId = context.HttpContext.TraceIdentifier
            };

            context.Result = new ViewResult
            {
                ViewName = "Error",
                ViewData = new Microsoft.AspNetCore.Mvc.ViewFeatures.ViewDataDictionary<ErrorViewModel>(
                    new Microsoft.AspNetCore.Mvc.ModelBinding.EmptyModelMetadataProvider(),
                    context.ModelState)
                {
                    Model = errorModel
                }
            };

            context.ExceptionHandled = true;
        }
    }
}
