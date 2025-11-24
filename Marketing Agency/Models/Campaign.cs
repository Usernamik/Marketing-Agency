using Marketing_Agency.Models.Base;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Marketing_Agency.Models
{
    public class Campaign : BaseEntity
    {

        public string Name { get; set; }
        public int ClientId { get; set; }
        public decimal Budget { get; set; }
        public DateTime StartDate { get; set; }
        public DateTime EndDate { get; set; }
        public string Status { get; set; } 
        public string Goal { get; set; } 
        // Навігаційні властивості
        public Client Client { get; set; }
        public ICollection<MarketingTask> Tasks { get; set; } = new List<MarketingTask>();
        public ICollection<Creative> Creatives { get; set; } = new List<Creative>();
        public ICollection<Approval> Approvals { get; set; } = new List<Approval>();
        public ICollection<Blocker> Blockers { get; set; } = new List<Blocker>();
        public Budget CampaignBudget { get; set; }
        public ICollection<PerformanceReport> PerformanceReports { get; set; } = new List<PerformanceReport>();
    }
}
