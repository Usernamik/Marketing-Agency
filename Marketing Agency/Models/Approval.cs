using Marketing_Agency.Models.Base;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Marketing_Agency.Models
{
    public class Approval : BaseEntity
    {
        public string ObjectType { get; set; }
        public string ApprovalStages { get; set; }
        public string CurrentStatus { get; set; }
        public string Comments { get; set; }
        public DateTime LastUpdated { get; set; }
        public int CampaignId { get; set; }
        public int? CreativeId { get; set; }

        // Навігаційні властивості
        public Campaign Campaign { get; set; }
        public Creative Creative { get; set; }
    }
}
