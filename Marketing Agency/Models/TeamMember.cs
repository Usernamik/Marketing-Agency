using Marketing_Agency.Models.Base;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Marketing_Agency.Models
{
    public class TeamMember : BaseEntity
    {
        public string FullName { get; set; }
        public string Position { get; set; }
        public string Role { get; set; }
        public string ContactPhone { get; set; }
        public string ContactEmail { get; set; }
        public int AccessLevel { get; set; }
        public bool IsActive { get; set; }

        // Навігаційні властивості
        public ICollection<MarketingTask> AssignedTasks { get; set; } = new List<MarketingTask>();
        public ICollection<Blocker> AssignedBlockers { get; set; } = new List<Blocker>();
    }
}
