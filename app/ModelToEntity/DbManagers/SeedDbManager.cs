using System.Linq.Expressions;
using Contracts.Interfaces;
using Entities;
using EntityFramework.DbContexts;
using Services;
using Shared.Enums;
using Shared.Utils;

namespace ModelToEntity.Repositories;

public class SeedDbManager: GenericRepository<SeedEntity>, ISeedRepository<SeedEntity>
{
    public SeedDbManager(JardinageonsDbContext context) : base(context) { }
    
    public Task<PagingResult<SeedEntity>> GetAll(OrderingCriteria orderingCriteria,  int index = 0, int count = 10)
    {
        throw new NotImplementedException();
    }
    
}