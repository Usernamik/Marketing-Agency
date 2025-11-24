using Marketing_Agency.Context;
using Marketing_Agency.Models;
using Microsoft.EntityFrameworkCore;

namespace Marketing_Agency.Services
{
    public class PerformanceReportQueryService
    {
        private readonly AppDbContext _context;

        public PerformanceReportQueryService(AppDbContext context)
        {
            _context = context;
        }

        public List<PerformanceReport> GetAllReports()
        {
            return _context.PerformanceReports
                .Include(pr => pr.Campaign)
                .Include(pr => pr.Creative)
                .ToList();
        }

        public PerformanceReport GetReportById(int id)
        {
            return _context.PerformanceReports
                .Include(pr => pr.Campaign)
                .Include(pr => pr.Creative)
                .FirstOrDefault(pr => pr.Id == id);
        }

        public List<PerformanceReport> GetReportsByCampaign(int campaignId)
        {
            return _context.PerformanceReports
                .Where(pr => pr.CampaignId == campaignId)
                .OrderByDescending(pr => pr.GeneratedDate)
                .ToList();
        }

        public List<PerformanceReport> GetReportsByCreative(int creativeId)
        {
            return _context.PerformanceReports
                .Where(pr => pr.CreativeId == creativeId)
                .ToList();
        }

        public List<PerformanceReport> GetReportsByPeriod(DateTime startDate, DateTime endDate)
        {
            return _context.PerformanceReports
                .Where(pr => pr.GeneratedDate >= startDate && pr.GeneratedDate <= endDate)
                .ToList();
        }
    }
}
