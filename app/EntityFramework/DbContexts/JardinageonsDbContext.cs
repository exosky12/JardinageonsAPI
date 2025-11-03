using Entities;
using Microsoft.EntityFrameworkCore;

namespace EntityFramework.DbContexts
{
    public class JardinageonsDbContext : DbContext
    {
        public DbSet<SeedEntity> Seeds { get; set; }

        public JardinageonsDbContext()
        {
            
        }

        public JardinageonsDbContext(DbContextOptions<JardinageonsDbContext> options)
            : base(options)
        {
        }

        protected override void OnConfiguring(DbContextOptionsBuilder options)
        {
            if (!options.IsConfigured)
            {
                var root = Directory.GetCurrentDirectory();
                var dbPath = Path.Combine(root, "jardinageons.db");
                options.UseSqlite($"Data Source={dbPath}");
            }
        }
    }

}