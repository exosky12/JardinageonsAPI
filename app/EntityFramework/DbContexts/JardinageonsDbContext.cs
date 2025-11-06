using DotNetEnv;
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
                Env.Load(Path.Combine(AppContext.BaseDirectory, "../../../../../../.env"));
                var dbUser = Environment.GetEnvironmentVariable("POSTGRES_USER");
                var dbPassword = Environment.GetEnvironmentVariable("POSTGRES_PASSWORD");
                var dbName = Environment.GetEnvironmentVariable("POSTGRES_DB");
                var dbHost = Environment.GetEnvironmentVariable("POSTGRES_HOST") ?? "db"; 

                var connectionString = $"Host={dbHost};Database={dbName};Username={dbUser};Password={dbPassword}";

                options.UseNpgsql(connectionString);
            }
        }
    }

}