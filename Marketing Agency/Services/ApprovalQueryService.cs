using Marketing_Agency.Context;
using Marketing_Agency.Models;
using Microsoft.EntityFrameworkCore;

namespace Marketing_Agency.Services
{
    public class ApprovalQueryService
    {
        private readonly AppDbContext _context;

        public ApprovalQueryService(AppDbContext context)
        {
            _context = context;
        }

        public List<Approval> GetAllApprovals()
        {
            return _context.Approvals
                .Include(a => a.Campaign)
                .Include(a => a.Creative)
                .ToList();
        }

        public Approval GetApprovalById(int id)
        {
            return _context.Approvals
                .Include(a => a.Campaign)
                .Include(a => a.Creative)
                .FirstOrDefault(a => a.Id == id);
        }

        public List<Approval> GetApprovalsByCampaign(int campaignId)
        {
            return _context.Approvals
                .Where(a => a.CampaignId == campaignId)
                .ToList();
        }

        public List<Approval> GetApprovalsByStatus(string status)
        {
            return _context.Approvals
                .Where(a => a.CurrentStatus == status)
                .ToList();
        }

        public List<Approval> GetApprovalsByCreative(int creativeId)
        {
            return _context.Approvals
                .Where(a => a.CreativeId == creativeId)
                .ToList();
        }
    }
}
