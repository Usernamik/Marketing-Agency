using Microsoft.EntityFrameworkCore;
using Marketing_Agency.Models;

namespace Marketing_Agency.Context
{
    public class AppDbContext : DbContext
    {
        public DbSet<Client> Clients { get; set; }
        public DbSet<Campaign> Campaigns { get; set; }
        public DbSet<MarketingTask> MarketingTasks { get; set; }
        public DbSet<Creative> Creatives { get; set; }
        public DbSet<Approval> Approvals { get; set; }
        public DbSet<Blocker> Blockers { get; set; }
        public DbSet<Budget> Budgets { get; set; }
        public DbSet<PerformanceReport> PerformanceReports { get; set; }
        public DbSet<TeamMember> TeamMembers { get; set; }

        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
        {
        }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // Конфігурація Client
            modelBuilder.Entity<Client>()
                .HasKey(c => c.Id);

            // Конфігурація Campaign
            modelBuilder.Entity<Campaign>()
                .HasOne(c => c.Client)
                .WithMany(cl => cl.Campaigns)
                .HasForeignKey(c => c.ClientId)
                .OnDelete(DeleteBehavior.Cascade);

            // Конфігурація MarketingTask
            modelBuilder.Entity<MarketingTask>()
                .HasOne(t => t.Campaign)
                .WithMany(c => c.Tasks)
                .HasForeignKey(t => t.CampaignId)
                .OnDelete(DeleteBehavior.Cascade);

            modelBuilder.Entity<MarketingTask>()
                .HasOne(t => t.AssignedTo)
                .WithMany(tm => tm.AssignedTasks)
                .HasForeignKey(t => t.AssignedToTeamMemberId)
                .OnDelete(DeleteBehavior.Restrict);

            // Конфігурація Creative
            modelBuilder.Entity<Creative>()
                .HasOne(cr => cr.Campaign)
                .WithMany(c => c.Creatives)
                .HasForeignKey(cr => cr.CampaignId)
                .OnDelete(DeleteBehavior.Cascade);

            // Конфігурація Approval
            modelBuilder.Entity<Approval>()
                .HasOne(a => a.Campaign)
                .WithMany(c => c.Approvals)
                .HasForeignKey(a => a.CampaignId)
                .OnDelete(DeleteBehavior.Cascade);

            modelBuilder.Entity<Approval>()
                .HasOne(a => a.Creative)
                .WithMany(cr => cr.Approvals)
                .HasForeignKey(a => a.CreativeId)
                .OnDelete(DeleteBehavior.NoAction);

            // Конфігурація Blocker
            modelBuilder.Entity<Blocker>()
                .HasOne(b => b.Campaign)
                .WithMany(c => c.Blockers)
                .HasForeignKey(b => b.CampaignId)
                .OnDelete(DeleteBehavior.Cascade);

            modelBuilder.Entity<Blocker>()
                .HasOne(b => b.MarketingTask)
                .WithMany(t => t.Blockers)
                .HasForeignKey(b => b.MarketingTaskId)
                .OnDelete(DeleteBehavior.NoAction);

            modelBuilder.Entity<Blocker>()
                .HasOne(b => b.ResponsibleTeamMember)
                .WithMany(tm => tm.AssignedBlockers)
                .HasForeignKey(b => b.ResponsibleTeamMemberId)
                .OnDelete(DeleteBehavior.Restrict);

            // Конфігурація Budget
            modelBuilder.Entity<Budget>()
                .HasOne(b => b.Campaign)
                .WithOne(c => c.CampaignBudget)
                .HasForeignKey<Budget>(b => b.CampaignId)
                .OnDelete(DeleteBehavior.Cascade);

            // Конфігурація PerformanceReport
            modelBuilder.Entity<PerformanceReport>()
                .HasOne(pr => pr.Campaign)
                .WithMany(c => c.PerformanceReports)
                .HasForeignKey(pr => pr.CampaignId)
                .OnDelete(DeleteBehavior.Cascade);

            modelBuilder.Entity<PerformanceReport>()
                .HasOne(pr => pr.Creative)
                .WithMany(cr => cr.PerformanceReports)
                .HasForeignKey(pr => pr.CreativeId)
                .OnDelete(DeleteBehavior.NoAction);
        }
    }
}
