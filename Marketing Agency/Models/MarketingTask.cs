using Marketing_Agency.Models.Base;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Marketing_Agency.Models
{
    public class MarketingTask : BaseEntity
    {
        public string Name { get; set; }
        public int CampaignId { get; set; }
        public int AssignedToTeamMemberId { get; set; }
        public DateTime Deadline { get; set; }
        public string Priority { get; set; } 
        public string Status { get; set; } 

        // Навігаційні властивості
        public Campaign Campaign { get; set; }
        public TeamMember AssignedTo { get; set; }
        public ICollection<Blocker> Blockers { get; set; } = new List<Blocker>();
    }
}
