using Marketing_Agency.Models.Base;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Marketing_Agency.Models
{
    public class Client : BaseEntity
    {
        public string CompanyName { get; set; }
        public string ContactPerson { get; set; }
        public string Phone { get; set; }
        public string Email { get; set; }
        public string Industry { get; set; }
        public int PriorityLevel { get; set; }
        public ICollection<Campaign> Campaigns { get; set; } = new List<Campaign>();
    }
}
