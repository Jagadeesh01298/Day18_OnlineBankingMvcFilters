namespace OnlineBankingMvcFilters.Services
{
    public interface IAuthService
    {
        bool IsLoggedIn();

        int? GetUserId();

        string? GetUsername();

        string? GetRole();
    }
}
