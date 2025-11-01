using Domain.Entities.Entities;
using Infrastructure.EF.DbContexts;
using Microsoft.EntityFrameworkCore;

namespace Stub;

public class StubbedContext : JardinageonsDbContext
{
    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.Entity<Seed>().HasData(
            new Seed
            {
                Id = 1,
                Name = "Tomato",
                Quantity = 10.0f,
                Germinationtime = 7,
                Description = "A juicy red tomato seed.",
                VegetableId = null,
                ExpiryDate = new DateTime(2027, 2, 2)
            },
            new Seed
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
    }
    
}