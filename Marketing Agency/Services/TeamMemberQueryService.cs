using Marketing_Agency.Context;
using Marketing_Agency.Models;
using Microsoft.EntityFrameworkCore;

namespace Marketing_Agency.Services
{
    public class TeamMemberQueryService
    {
        private readonly AppDbContext _context;

        public TeamMemberQueryService(AppDbContext context)
        {
            _context = context;
        }

        public List<TeamMember> GetAllTeamMembers()
        {
            return _context.TeamMembers
                .Include(tm => tm.AssignedTasks)
                .Include(tm => tm.AssignedBlockers)
                .ToList();
        }

        public TeamMember GetTeamMemberById(int id)
        {
            return _context.TeamMembers
                .Include(tm => tm.AssignedTasks)
                .Include(tm => tm.AssignedBlockers)
                .FirstOrDefault(tm => tm.Id == id);
        }

        public List<TeamMember> GetActiveTeamMembers()
        {
            return _context.TeamMembers
                .Where(tm => tm.IsActive)
                .ToList();
        }

        public List<TeamMember> GetTeamMembersByRole(string role)
        {
            return _context.TeamMembers
                .Where(tm => tm.Role == role)
                .ToList();
        }

        public TeamMember GetTeamMemberByEmail(string email)
        {
            return _context.TeamMembers
                .FirstOrDefault(tm => tm.ContactEmail == email);
        }
    }
}
