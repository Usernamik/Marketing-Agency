using Marketing_Agency.Models.Base;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Marketing_Agency.Models
{
    public class Creative : BaseEntity
    {
        public string FileName { get; set; }
        public string ContentFormat { get; set; } // банер, відео, текст
        public string Version { get; set; }
        public string ApprovalStatus { get; set; }
        public bool LegalCheckIndicator { get; set; }
        public int CampaignId { get; set; }

        // Навігаційні властивості
        public Campaign Campaign { get; set; }
        public ICollection<Approval> Approvals { get; set; } = new List<Approval>();
        public ICollection<PerformanceReport> PerformanceReports { get; set; } = new List<PerformanceReport>();
    }
}
