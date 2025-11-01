using Domain.Entities.Entities;
using Microsoft.EntityFrameworkCore;

namespace Infrastructure.EF.DbContexts
{
    public class JardinageonsDbContext : DbContext
    {
        public DbSet<Seed> Seeds { get; set; }

        protected override void OnConfiguring(DbContextOptionsBuilder options)
        {
            if (!options.IsConfigured)
            {
                var root = Directory.GetCurrentDirectory();
                var dbPath = Path.Combine(root, "jardinageons.db");
                options.UseSqlite($"Data Source={dbPath}");            }
        }
    }
}