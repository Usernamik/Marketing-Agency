using Marketing_Agency.Context;
using Marketing_Agency.Models;
using Microsoft.EntityFrameworkCore;

namespace Marketing_Agency.Services
{
    public class BudgetQueryService
    {
        private readonly AppDbContext _context;

        public BudgetQueryService(AppDbContext context)
        {
            _context = context;
        }

        public List<Budget> GetAllBudgets()
        {
            return _context.Budgets
                .Include(b => b.Campaign)
                .ToList();
        }

        public Budget GetBudgetById(int id)
        {
            return _context.Budgets
                .Include(b => b.Campaign)
                .FirstOrDefault(b => b.Id == id);
        }

        public Budget GetBudgetByCampaign(int campaignId)
        {
            return _context.Budgets
                .FirstOrDefault(b => b.CampaignId == campaignId);
        }

        public List<Budget> GetBudgetsByCurrency(string currency)
        {
            return _context.Budgets
                .Where(b => b.Currency == currency)
                .ToList();
        }

        public List<Budget> GetLowBudgets(decimal threshold)
        {
            return _context.Budgets
                .Where(b => b.RemainingAmount < threshold)
                .ToList();
        }
    }
}
