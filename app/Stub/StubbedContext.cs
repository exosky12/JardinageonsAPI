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
                GerminationTime = 7,
                Description = "A juicy red tomato seed.",
                VegetableId = null,
                ExpiryDate = new DateTime(2025, 11, 5, 10, 41, 32, DateTimeKind.Utc)
            },
            new SeedEntity
            {
                Id = 2,
                Name = "Carrot",
                Quantity = 15.0f,
                GerminationTime = 10,
                Description = "A crunchy orange carrot seed.",
                VegetableId = null,
                ExpiryDate = new DateTime(2025, 11, 5, 10, 41, 32, DateTimeKind.Utc)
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

        modelBuilder.Entity<GardenEntity>().HasData(
           new GardenEntity
           {
               Id = 1,
               Name = "Jardin1",
               Canvas_JSON = "jardinVide1"

           },
           new GardenEntity
           {
               Id = 2,
               Name = "Jardin2",
               Canvas_JSON = "jardinVide2"


           }

       );

        modelBuilder.Entity<AdviceEntity>().HasData(
            new AdviceEntity
            {
                Id = 1,
                Month = "Janvier",
                Titre = "Oignon",
                Advice = "En Janvier, plantez des oignons pour une récolte abondante au printemps."

            },
            new AdviceEntity
            {
                Id = 2,
                Month = "Février",
                Titre = "Laitue",
                Advice = "En Février, semez des graines de laitue à l'intérieur pour les transplanter plus tard dans le jardin."

            }
        );

        modelBuilder.Entity<HarvestEntity>().HasData(
            new HarvestEntity
            {
                Id = 1,
                PlantId = 3,
                Date = new DateTime(2025, 9, 29),
                Quantity = 21,
                Description = "Gabin"
            }
        );
    }
}
