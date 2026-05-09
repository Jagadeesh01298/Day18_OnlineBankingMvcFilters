using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Abstractions;
using Microsoft.AspNetCore.Mvc.Filters;
using Microsoft.AspNetCore.Routing;
using Moq;
using OnlineBankingMvcFilters.Filters;
using OnlineBankingMvcFilters.Models;
using OnlineBankingMvcFilters.Services;

namespace OnlineBankingMvcFilters.Tests
{
    public class FilterTests
    {
        [Fact]
        public void AuthenticationFilter_ShouldRedirectToLogin_WhenUserIsNotLoggedIn()
        {
            Mock<IAuthService> authServiceMock = new Mock<IAuthService>();
            Mock<IAppLogger> loggerMock = new Mock<IAppLogger>();

            authServiceMock
                .Setup(service => service.IsLoggedIn())
                .Returns(false);

            BankingAuthenticationFilter filter = new BankingAuthenticationFilter(
                authServiceMock.Object,
                loggerMock.Object);

            AuthorizationFilterContext context = CreateAuthorizationContext();

            filter.OnAuthorizationAsync(context).Wait();

            Assert.NotNull(context.Result);
            Assert.IsType<RedirectToActionResult>(context.Result);

            RedirectToActionResult result = (RedirectToActionResult)context.Result;

            Assert.Equal("Login", result.ActionName);
            Assert.Equal("Account", result.ControllerName);
        }

        [Fact]
        public void AuthenticationFilter_ShouldAllowAccess_WhenUserIsLoggedIn()
        {
            Mock<IAuthService> authServiceMock = new Mock<IAuthService>();
            Mock<IAppLogger> loggerMock = new Mock<IAppLogger>();

            authServiceMock
                .Setup(service => service.IsLoggedIn())
                .Returns(true);

            BankingAuthenticationFilter filter = new BankingAuthenticationFilter(
                authServiceMock.Object,
                loggerMock.Object);

            AuthorizationFilterContext context = CreateAuthorizationContext();

            filter.OnAuthorizationAsync(context).Wait();

            Assert.Null(context.Result);
        }

        [Fact]
        public void RoleAuthorizationFilter_ShouldRedirectToAccessDenied_WhenUserIsNotAdmin()
        {
            Mock<IAuthService> authServiceMock = new Mock<IAuthService>();
            Mock<IAppLogger> loggerMock = new Mock<IAppLogger>();

            authServiceMock
                .Setup(service => service.GetRole())
                .Returns("Customer");

            authServiceMock
                .Setup(service => service.GetUsername())
                .Returns("customer");

            RoleAuthorizationFilter filter = new RoleAuthorizationFilter(
                authServiceMock.Object,
                loggerMock.Object);

            AuthorizationFilterContext context = CreateAuthorizationContext();

            filter.OnAuthorizationAsync(context).Wait();

            Assert.NotNull(context.Result);
            Assert.IsType<RedirectToActionResult>(context.Result);

            RedirectToActionResult result = (RedirectToActionResult)context.Result;

            Assert.Equal("AccessDenied", result.ActionName);
            Assert.Equal("Account", result.ControllerName);
        }

        [Fact]
        public void RoleAuthorizationFilter_ShouldAllowAccess_WhenUserIsAdmin()
        {
            Mock<IAuthService> authServiceMock = new Mock<IAuthService>();
            Mock<IAppLogger> loggerMock = new Mock<IAppLogger>();

            authServiceMock
                .Setup(service => service.GetRole())
                .Returns("Admin");

            RoleAuthorizationFilter filter = new RoleAuthorizationFilter(
                authServiceMock.Object,
                loggerMock.Object);

            AuthorizationFilterContext context = CreateAuthorizationContext();

            filter.OnAuthorizationAsync(context).Wait();

            Assert.Null(context.Result);
        }

        [Fact]
        public void GlobalExceptionFilter_ShouldHandleException_AndReturnErrorView()
        {
            Mock<IAppLogger> loggerMock = new Mock<IAppLogger>();

            GlobalExceptionFilter filter = new GlobalExceptionFilter(loggerMock.Object);

            ExceptionContext context = new ExceptionContext(
                new ActionContext(
                    new DefaultHttpContext(),
                    new RouteData(),
                    new ActionDescriptor()),
                new List<IFilterMetadata>())
            {
                Exception = new Exception("Test exception")
            };

            filter.OnException(context);

            Assert.True(context.ExceptionHandled);
            Assert.NotNull(context.Result);
            Assert.IsType<ViewResult>(context.Result);

            ViewResult result = (ViewResult)context.Result;

            Assert.Equal("Error", result.ViewName);
            Assert.IsType<ErrorViewModel>(result.Model);
        }

        private AuthorizationFilterContext CreateAuthorizationContext()
        {
            return new AuthorizationFilterContext(
                new ActionContext(
                    new DefaultHttpContext(),
                    new RouteData(),
                    new ActionDescriptor()),
                new List<IFilterMetadata>());
        }
    }
}
