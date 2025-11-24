using Microsoft.EntityFrameworkCore.Design;
using Microsoft.EntityFrameworkCore;
using Marketing_Agency.Context;

namespace Marketing_Agency.Extension
{
    public class DbInitializerDesignTimeDbContextFactory : IDesignTimeDbContextFactory<AppDbContext>
    {
        public AppDbContext CreateDbContext(string[] args)
        {
            var optionsBuilder = new DbContextOptionsBuilder<AppDbContext>();
            optionsBuilder.UseSqlServer("Server=(localdb)\\mssqllocaldb;Database=MarketingAgencyDb;Trusted_Connection=true;TrustServerCertificate=true;");
            return new AppDbContext(optionsBuilder.Options);
        }
    }
}
