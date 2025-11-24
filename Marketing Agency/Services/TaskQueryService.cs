using Marketing_Agency.Context;
using Marketing_Agency.Models;
using Microsoft.EntityFrameworkCore;

namespace Marketing_Agency.Services
{
    public class TaskQueryService
    {
        private readonly AppDbContext _context;

        public TaskQueryService(AppDbContext context)
        {
            _context = context;
        }

        public List<MarketingTask> GetAllTasks()
        {
            return _context.MarketingTasks
                .Include(t => t.Campaign)
                .Include(t => t.AssignedTo)
                .ToList();
        }

        public MarketingTask GetTaskById(int id)
        {
            return _context.MarketingTasks
                .Include(t => t.Campaign)
                .Include(t => t.AssignedTo)
                .Include(t => t.Blockers)
                .FirstOrDefault(t => t.Id == id);
        }

        public List<MarketingTask> GetTasksByCampaign(int campaignId)
        {
            return _context.MarketingTasks
                .Where(t => t.CampaignId == campaignId)
                .Include(t => t.AssignedTo)
                .ToList();
        }

        public List<MarketingTask> GetTasksByAssignee(int teamMemberId)
        {
            return _context.MarketingTasks
                .Where(t => t.AssignedToTeamMemberId == teamMemberId)
                .Include(t => t.Campaign)
                .ToList();
        }

        public List<MarketingTask> GetTasksByPriority(string priority)
        {
            return _context.MarketingTasks
                .Where(t => t.Priority == priority)
                .Include(t => t.AssignedTo)
                .ToList();
        }

        public List<MarketingTask> GetTasksByStatus(string status)
        {
            return _context.MarketingTasks
                .Where(t => t.Status == status)
                .ToList();
        }
    }
}
