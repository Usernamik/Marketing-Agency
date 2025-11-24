using Marketing_Agency.Context;
using Marketing_Agency.Models;
using Microsoft.EntityFrameworkCore;

namespace Marketing_Agency.Services
{
    public class ClientQueryService
    {
        private readonly AppDbContext _context;

        public ClientQueryService(AppDbContext context)
        {
            _context = context;
        }

        public List<Client> GetAllClients()
        {
            return _context.Clients
                .Include(c => c.Campaigns)
                .ToList();
        }

        public Client GetClientById(int id)
        {
            return _context.Clients
                .Include(c => c.Campaigns)
                .FirstOrDefault(c => c.Id == id);
        }

        public List<Client> GetClientsByIndustry(string industry)
        {
            return _context.Clients
                .Where(c => c.Industry == industry)
                .Include(c => c.Campaigns)
                .ToList();
        }

        public List<Client> GetHighPriorityClients()
        {
            return _context.Clients
                .Where(c => c.PriorityLevel > 0)
                .OrderByDescending(c => c.PriorityLevel)
                .ToList();
        }
    }
}
