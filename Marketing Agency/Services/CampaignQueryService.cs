using Marketing_Agency.Context;
using Marketing_Agency.Models;
using Microsoft.EntityFrameworkCore;

namespace Marketing_Agency.Services
{
    public class CampaignQueryService
    {
        private readonly AppDbContext _context;

        public CampaignQueryService(AppDbContext context)
        {
            _context = context;
        }

        public List<Campaign> GetAllCampaigns()
        {
            return _context.Campaigns
                .Include(c => c.Client)
                .Include(c => c.Tasks)
                .Include(c => c.Creatives)
                .ToList();
        }

        public Campaign GetCampaignById(int id)
        {
            return _context.Campaigns
                .Include(c => c.Client)
                .Include(c => c.Tasks)
                .Include(c => c.Creatives)
                .Include(c => c.Blockers)
                .Include(c => c.CampaignBudget)
                .FirstOrDefault(c => c.Id == id);
        }

        public List<Campaign> GetActiveCampaigns()
        {
            return _context.Campaigns
                .Where(c => c.Status == "активна")
                .Include(c => c.Client)
                .ToList();
        }

        public List<Campaign> GetCampaignsByClient(int clientId)
        {
            return _context.Campaigns
                .Where(c => c.ClientId == clientId)
                .Include(c => c.Tasks)
                .Include(c => c.Creatives)
                .ToList();
        }

        public List<Campaign> GetCampaignsByGoal(string goal)
        {
            return _context.Campaigns
                .Where(c => c.Goal == goal)
                .ToList();
        }
    }
}
