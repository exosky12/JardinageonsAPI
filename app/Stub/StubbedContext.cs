using Entities;
using EntityFramework.DbContexts;
using Microsoft.EntityFrameworkCore;

namespace Stub;

public class StubbedContext : JardinageonsDbContext
{
    public StubbedContext(DbContextOptions<JardinageonsDbContext> options)
        : base(options)
    {
    }

    public StubbedContext(): base()
    {
    }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.Entity<SeedEntity>().HasData(
            new SeedEntity
            {
                Id = 1,
                Name = "Tomato",
                Quantity = 10.0f,
                Germinationtime = 7,
                Description = "A juicy red tomato seed.",
                VegetableId = null,
                ExpiryDate = new DateTime(2025, 11, 5, 10, 41, 32, DateTimeKind.Utc)
            },
            new SeedEntity
            {
                Id = 2,
                Name = "Carrot",
                Quantity = 15.0f,
                Germinationtime = 10,
                Description = "A crunchy orange carrot seed.",
                VegetableId = null,
                ExpiryDate = new DateTime(2025, 11, 5, 10, 41, 32, DateTimeKind.Utc)
            }
            // new HarvestEntity
            // {
            //     Id = 1,
            //     HarvestTime = new DateTime(2024, 5, 1),
            //     Description = "test harvest",
            //     Quantity = 5,
            //     VegetableId = null,
            // }
        );
    }
}