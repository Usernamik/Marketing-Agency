using Marketing_Agency.Context;
using Marketing_Agency.Models;
using Microsoft.EntityFrameworkCore;

namespace Marketing_Agency.Services
{
    public class BlockerQueryService
    {
        private readonly AppDbContext _context;

        public BlockerQueryService(AppDbContext context)
        {
            _context = context;
        }

        public List<Blocker> GetAllBlockers()
        {
            return _context.Blockers
                .Include(b => b.Campaign)
                .Include(b => b.MarketingTask)
                .Include(b => b.ResponsibleTeamMember)
                .ToList();
        }

        public Blocker GetBlockerById(int id)
        {
            return _context.Blockers
                .Include(b => b.Campaign)
                .Include(b => b.MarketingTask)
                .Include(b => b.ResponsibleTeamMember)
                .FirstOrDefault(b => b.Id == id);
        }

        public List<Blocker> GetBlockersByCampaign(int campaignId)
        {
            return _context.Blockers
                .Where(b => b.CampaignId == campaignId)
                .ToList();
        }

        public List<Blocker> GetActiveBlockers()
        {
            return _context.Blockers
                .Where(b => b.BlockerStatus == "активний")
                .ToList();
        }

        public List<Blocker> GetBlockersByResponsible(int teamMemberId)
        {
            return _context.Blockers
                .Where(b => b.ResponsibleTeamMemberId == teamMemberId)
                .ToList();
        }
    }
}
