using Contracts.Interfaces;
using Entities;
using EntityFramework.DbContexts;
using Services;

namespace ModelToEntity.Repositories;

public class HarvestDbManager : GenericRepository<HarvestEntity>, IHarvestRepository<HarvestEntity, HarvestEntity>
{
    public HarvestDbManager(JardinageonsDbContext context) : base(context)
    {
    }
}
