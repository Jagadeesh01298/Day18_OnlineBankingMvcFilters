using OnlineBankingMvcFilters.Models;

namespace OnlineBankingMvcFilters.Services
{
    public interface IBankingService
    {
        List<UserInfo> GetAllUsers();

        UserInfo? ValidateUser(string username, string password);

        List<BankAccount> GetAccountsByUserId(int userId);

        List<BankAccount> GetAllAccounts();

        List<BankTransaction> GetTransactionsByUserId(int userId);

        bool TransferMoney(int userId, string fromAccountNumber, string toAccountNumber, decimal amount);
    }
}
