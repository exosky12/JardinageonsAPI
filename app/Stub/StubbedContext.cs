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
                ExpiryDate = new DateTime(2027, 2, 2)
            },
            new SeedEntity
            {
                Id = 2,
                Name = "Carrot",
                Quantity = 15.0f,
                Germinationtime = 10,
                Description = "A crunchy orange carrot seed.",
                VegetableId = null,
                ExpiryDate = new DateTime(2027, 2, 2)
            }
        );
        modelBuilder.Entity<VegetableEntity>().HasData(
            new VegetableEntity
            {
                Id = 1,
                Name = "Tomato",
                GerminationTime = 7,
                Description = "A juicy red tomato.",
                SowingStart = new DateTime(2025, 3, 1),
                SowingEnd = new DateTime(2025, 5, 1),
                HarvestStart = new DateTime(2025, 6, 15),
                HarvestEnd = new DateTime(2025, 9, 30)
            },
            new VegetableEntity
            {
                Id = 2,
                Name = "Carrot",
                GerminationTime = 10,
                Description = "A crunchy orange carrot.",
                SowingStart = new DateTime(2025, 2, 15),
                SowingEnd = new DateTime(2025, 6, 15),
                HarvestStart = new DateTime(2025, 5, 15),
                HarvestEnd = new DateTime(2025, 9, 30)
            }
        );
    }
}