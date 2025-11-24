using Marketing_Agency.Context;
using Marketing_Agency.Models;
using Microsoft.EntityFrameworkCore;

namespace Marketing_Agency.Services
{
    public class CreativeQueryService
    {
        private readonly AppDbContext _context;

        public CreativeQueryService(AppDbContext context)
        {
            _context = context;
        }

        public List<Creative> GetAllCreatives()
        {
            return _context.Creatives
                .Include(c => c.Campaign)
                .ToList();
        }

        public Creative GetCreativeById(int id)
        {
            return _context.Creatives
                .Include(c => c.Campaign)
                .Include(c => c.Approvals)
                .Include(c => c.PerformanceReports)
                .FirstOrDefault(c => c.Id == id);
        }

        public List<Creative> GetCreativesByCampaign(int campaignId)
        {
            return _context.Creatives
                .Where(c => c.CampaignId == campaignId)
                .ToList();
        }

        public List<Creative> GetCreativesByFormat(string contentFormat)
        {
            return _context.Creatives
                .Where(c => c.ContentFormat == contentFormat)
                .ToList();
        }

        public List<Creative> GetCreativesByApprovalStatus(string status)
        {
            return _context.Creatives
                .Where(c => c.ApprovalStatus == status)
                .ToList();
        }

        public List<Creative> GetCreativesRequiringLegalCheck()
        {
            return _context.Creatives
                .Where(c => !c.LegalCheckIndicator)
                .ToList();
        }
    }
}
