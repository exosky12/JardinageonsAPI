using Entities;
using Microsoft.EntityFrameworkCore;

namespace EntityFramework.DbContexts
{
    public class JardinageonsDbContext : DbContext
    {
        public DbSet<SeedEntity> Seeds { get; set; }

        public DbSet<GardenEntity> Gardens { get; set; }

        public DbSet<AdviceEntity> Advices { get; set; }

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
                options.UseSqlite($"Data Source=jardinageons.db");
            }
        }
    }

}