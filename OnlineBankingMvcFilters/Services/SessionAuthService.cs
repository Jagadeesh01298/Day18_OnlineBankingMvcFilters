namespace OnlineBankingMvcFilters.Services
{
    public class SessionAuthService : IAuthService
    {
        private readonly IHttpContextAccessor _httpContextAccessor;

        public SessionAuthService(IHttpContextAccessor httpContextAccessor)
        {
            _httpContextAccessor = httpContextAccessor;
        }

        public bool IsLoggedIn()
        {
            string? username = _httpContextAccessor.HttpContext?.Session.GetString("Username");

            return !string.IsNullOrEmpty(username);
        }

        public int? GetUserId()
        {
            return _httpContextAccessor.HttpContext?.Session.GetInt32("UserId");
        }

        public string? GetUsername()
        {
            return _httpContextAccessor.HttpContext?.Session.GetString("Username");
        }

        public string? GetRole()
        {
            return _httpContextAccessor.HttpContext?.Session.GetString("Role");
        }
    }
}
