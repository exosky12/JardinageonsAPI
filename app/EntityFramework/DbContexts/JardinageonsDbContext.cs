using DotNetEnv;
using Entities;
using Microsoft.EntityFrameworkCore;

namespace EntityFramework.DbContexts
{
    public class JardinageonsDbContext : DbContext
    {
        public DbSet<SeedEntity> Seeds { get; set; }
        public DbSet<HarvestEntity> Harvests { get; set; }
        public DbSet<VegetableEntity> Vegetables { get; set; }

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
                var dbUser = Environment.GetEnvironmentVariable("POSTGRES_USER");
                var dbPassword = Environment.GetEnvironmentVariable("POSTGRES_PASSWORD");
                var dbName = Environment.GetEnvironmentVariable("POSTGRES_DB");
                var dbServer = Environment.GetEnvironmentVariable("POSTGRES_SERVER");

                var connectionString = $"Host={dbServer};Database={dbName};Username={dbUser};Password={dbPassword}";

                options.UseNpgsql(connectionString);
            }
        }
    }

}