using System.ComponentModel.DataAnnotations;

namespace LifeHacks.Models
{
    public enum FinanceType
    {
        Income,
        Expense
    }

    public class FinanceEntry : BaseActivity
    {
        [Range(0, double.MaxValue)]
        public decimal Amount { get; set; }

        public FinanceType Type { get; set; }

        [Required]
        public string Category { get; set; } = string.Empty;

        public string Description { get; set; } = string.Empty;
    }
}
