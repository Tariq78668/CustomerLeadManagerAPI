using CustomerLeadManagerModels.Entities;
using Microsoft.EntityFrameworkCore;

namespace CustomerLeadManagerDataService
{
    public class AppDbContext : DbContext
    {
        public DbSet<Customer> Customers { get; set; }
        public DbSet<Lead> Leads { get; set; }
        public DbSet<CustomerImage> CustomerImages { get; set; }
        public DbSet<LeadImage> LeadImages { get; set; }

        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }
    }
}
