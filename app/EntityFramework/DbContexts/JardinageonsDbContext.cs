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
                Env.Load(Path.Combine(AppContext.BaseDirectory, "../../../../../.env"));

                var dbUser = Environment.GetEnvironmentVariable("PGUSER");
                var dbPassword = Environment.GetEnvironmentVariable("PGPASSWORD");
                var dbName = Environment.GetEnvironmentVariable("PGDATABASE");
                var dbServer = Environment.GetEnvironmentVariable("PGSERVER");

                var connectionString = $"Host={dbServer};Database={dbName};Username={dbUser};Password={dbPassword}";

                options.UseNpgsql(connectionString);
            }
        }
    }

}