using Contracts.Interfaces;
using Entities;
using EntityFramework.DbContexts;
using Services;

namespace ModelToEntity.Repositories;

public class GardenDbManager : GenericRepository<GardenEntity>, IGardenRepository<GardenEntity, GardenEntity>
{
    public GardenDbManager(JardinageonsDbContext context) : base(context)
    {
    }
}
