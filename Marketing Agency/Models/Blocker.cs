using Marketing_Agency.Models.Base;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Marketing_Agency.Models
{
    public class Blocker : BaseEntity
    {
        public string Description { get; set; }
        public int ResponsibleTeamMemberId { get; set; }
        public DateTime CreatedDate { get; set; }
        public DateTime? ResolvedDate { get; set; }
        public string BlockerStatus { get; set; } 
        public int CampaignId { get; set; }
        public int? MarketingTaskId { get; set; }

        // Навігаційні властивості
        public Campaign Campaign { get; set; }
        public MarketingTask MarketingTask { get; set; }
        public TeamMember ResponsibleTeamMember { get; set; }
    }
}
