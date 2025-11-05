using Entities;
using Microsoft.EntityFrameworkCore;

namespace EntityFramework.DbContexts
{
    public class JardinageonsDbContext : DbContext
    {
        public DbSet<SeedEntity> Seeds { get; set; }
        public DbSet<HarvestEntity> Harvests { get; set; }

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
                options.UseNpgsql(@"host=localhost;database=postgres;user id=postgres;password=jardinageons;");
            }
        }
    }

}