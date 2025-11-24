using Marketing_Agency.Models.Base;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Marketing_Agency.Models
{
    public class Budget : BaseEntity
    {
        public decimal TotalAmount { get; set; }
        public decimal SpentAmount { get; set; }
        public decimal RemainingAmount { get; set; }
        public string Currency { get; set; }
        public DateTime BudgetPeriodStart { get; set; }
        public DateTime BudgetPeriodEnd { get; set; }
        public int CampaignId { get; set; }

        // Навігаційні властивості
        public Campaign Campaign { get; set; }
    }
}
