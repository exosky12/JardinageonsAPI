using Contracts.Interfaces;
using Entities;
using EntityFramework.DbContexts;
using Services;

namespace ModelToEntity.Repositories;

public class SeedDbManager: GenericRepository<SeedEntity>, ISeedRepository<SeedEntity, SeedEntity>
{
    public SeedDbManager(JardinageonsDbContext context) : base(context) { }
}
