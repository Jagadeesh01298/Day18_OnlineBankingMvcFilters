namespace OnlineBankingMvcFilters.Models
{
    public class BankTransaction
    {
        public int TransactionId { get; set; }

        public int UserId { get; set; }

        public string TransactionType { get; set; } = string.Empty;

        public decimal Amount { get; set; }

        public DateTime TransactionDate { get; set; }

        public string Description { get; set; } = string.Empty;
    }
}