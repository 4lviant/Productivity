using Microsoft.EntityFrameworkCore;
using Productivity.Models;

namespace Productivity.Context
{
    public class dbContext : DbContext
    {
        public dbContext(DbContextOptions<dbContext> options) : base(options) { }
        public DbSet<Category> productivity_category { get; set; }
        public DbSet<Provider> provider { get; set; }
        public DbSet<ProductivityViewModel> ProductivitySearch { get; set; }
        public DbSet<SearchCardNo> productivitySearchbyCardNo { get; set; }
        public DbSet<Participant> productivity_partisipant { get; set; }
        public DbSet<MonitoringViewModel> MonitoringSearch { get; set; }
        public DbSet<SearchCases> SearchbyCases { get; set; }
        public DbSet<Users> users { get; set; }
    }
}

