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
        
    }
}