using Contracts.Interfaces;
using Entities;
using EntityFramework.DbContexts;

namespace Services;

public class SeedRepository : GenericRepository<SeedEntity>, ISeedRepository<SeedEntity, SeedEntity>
{

    public SeedRepository(JardinageonsDbContext context) : base(context)
    {
    }
}
