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
    }
}