namespace OnlineBankingMvcFilters.Models
{
    public class BankAccount
    {
        public int AccountId { get; set; }

        public int UserId { get; set; }

        public string AccountNumber { get; set; } = string.Empty;

        public string AccountType { get; set; } = string.Empty;

        public decimal Balance { get; set; }
    }
}
