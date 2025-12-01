using Contracts.Interfaces;
using Entities;
using EntityFramework.DbContexts;
using Shared.Enums;
using Shared.Utils;

namespace Services;

public class SeedRepository : GenericRepository<SeedEntity>, ISeedRepository<SeedEntity>
{

    protected readonly static Dictionary<OrderingCriteria, Func<IQueryable<SeedEntity>, IQueryable<SeedEntity>>>
        orderingFactory
            = new Dictionary<OrderingCriteria, Func<IQueryable<SeedEntity>, IQueryable<SeedEntity>>>()
            {
                [OrderingCriteria.None] = query => query,
            };

    public SeedRepository(JardinageonsDbContext context) : base(context)
    {
    }


    
    public Task<PagingResult<SeedEntity>> GetAll(OrderingCriteria criterium = OrderingCriteria.None, int index = 0, int count = 10)
    {
        return Task.FromResult(GetItems(orderBy: orderingFactory[criterium], index, count));
    }

}