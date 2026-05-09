using OnlineBankingMvcFilters.Models;

namespace OnlineBankingMvcFilters.Services
{
    public class BankingService : IBankingService
    {
        private static readonly List<UserInfo> Users = new List<UserInfo>
        {
            new UserInfo
            {
                UserId = 1,
                Username = "customer",
                Password = "password",
                Role = "Customer"
            },
            new UserInfo
            {
                UserId = 2,
                Username = "admin",
                Password = "admin123",
                Role = "Admin"
            }
        };

        private static readonly List<BankAccount> Accounts = new List<BankAccount>
        {
            new BankAccount
            {
                AccountId = 1,
                UserId = 1,
                AccountNumber = "1001",
                AccountType = "Savings",
                Balance = 50000
            },
            new BankAccount
            {
                AccountId = 2,
                UserId = 1,
                AccountNumber = "1002",
                AccountType = "Current",
                Balance = 25000
            },
            new BankAccount
            {
                AccountId = 3,
                UserId = 2,
                AccountNumber = "2001",
                AccountType = "Admin Account",
                Balance = 100000
            }
        };

        private static readonly List<BankTransaction> Transactions = new List<BankTransaction>
        {
            new BankTransaction
            {
                TransactionId = 1,
                UserId = 1,
                TransactionType = "Deposit",
                Amount = 10000,
                TransactionDate = DateTime.Now.AddDays(-2),
                Description = "Salary credited"
            },
            new BankTransaction
            {
                TransactionId = 2,
                UserId = 1,
                TransactionType = "Withdraw",
                Amount = 2000,
                TransactionDate = DateTime.Now.AddDays(-1),
                Description = "ATM withdrawal"
            }
        };

        public List<UserInfo> GetAllUsers()
        {
            return Users;
        }

        public UserInfo? ValidateUser(string username, string password)
        {
            return Users.FirstOrDefault(u =>
                u.Username == username &&
                u.Password == password);
        }

        public List<BankAccount> GetAccountsByUserId(int userId)
        {
            return Accounts
                .Where(a => a.UserId == userId)
                .ToList();
        }

        public List<BankAccount> GetAllAccounts()
        {
            return Accounts;
        }

        public List<BankTransaction> GetTransactionsByUserId(int userId)
        {
            return Transactions
                .Where(t => t.UserId == userId)
                .OrderByDescending(t => t.TransactionDate)
                .ToList();
        }

        public bool TransferMoney(int userId, string fromAccountNumber, string toAccountNumber, decimal amount)
        {
            BankAccount? fromAccount = Accounts.FirstOrDefault(a =>
                a.UserId == userId &&
                a.AccountNumber == fromAccountNumber);

            BankAccount? toAccount = Accounts.FirstOrDefault(a =>
                a.AccountNumber == toAccountNumber);

            if (fromAccount == null || toAccount == null)
            {
                return false;
            }

            if (fromAccount.Balance < amount)
            {
                return false;
            }

            fromAccount.Balance -= amount;
            toAccount.Balance += amount;

            Transactions.Add(new BankTransaction
            {
                TransactionId = Transactions.Count + 1,
                UserId = userId,
                TransactionType = "Transfer",
                Amount = amount,
                TransactionDate = DateTime.Now,
                Description = $"Transferred ₹{amount} from {fromAccountNumber} to {toAccountNumber}"
            });

            return true;
        }
    }
}
