using Contracts.Interfaces;
using Entities;
using EntityFramework.DbContexts;
using Services;

namespace ModelToEntity.Repositories;

public class VegetableDbManager : GenericRepository<VegetableEntity>, IVegetableRepository<VegetableEntity, VegetableEntity>
{
    public VegetableDbManager(JardinageonsDbContext context) : base(context)
    {
    }
}
