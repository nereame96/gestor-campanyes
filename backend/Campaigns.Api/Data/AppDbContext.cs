using Campaigns.Api.Entities;
using Microsoft.EntityFrameworkCore;

namespace Campaigns.Api.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
        {
        }

        public DbSet<Campaign> Campaigns { get; set; }
    }
}
