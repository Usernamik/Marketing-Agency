using Marketing_Agency.Models.Base;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Marketing_Agency.Models
{
    public class PerformanceReport : BaseEntity
    {
        public DateTime ReportPeriodStart { get; set; }
        public DateTime ReportPeriodEnd { get; set; }
        public string KeyMetrics { get; set; }
        public string AchievedResults { get; set; }
        public string Recommendations { get; set; }
        public DateTime GeneratedDate { get; set; }
        public int CampaignId { get; set; }
        public int? CreativeId { get; set; }

        // Навігаційні властивості
        public Campaign Campaign { get; set; }
        public Creative Creative { get; set; }
    }
}
