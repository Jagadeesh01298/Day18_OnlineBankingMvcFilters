using System.ComponentModel.DataAnnotations;

namespace OnlineBankingMvcFilters.Models
{
    public class TransferViewModel
    {
        [Required]
        public string FromAccountNumber { get; set; } = string.Empty;

        [Required]
        public string ToAccountNumber { get; set; } = string.Empty;

        [Required]
        [Range(1, 1000000)]
        public decimal Amount { get; set; }
    }
}
