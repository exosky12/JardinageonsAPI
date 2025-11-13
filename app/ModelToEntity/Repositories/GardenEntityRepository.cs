using Entities;
using Microsoft.EntityFrameworkCore;
using Shared.Enums;

namespace ModelToEntity.Repositories;

public class GardenEntityRepository
{
    private DbContext Context { get; set; }
    private DbSet<GardenEntity> Set { get; set; }

    public GardenEntityRepository(DbContext context)
    {
        Context = context;
        Set = Context.Set<GardenEntity>();
    }

    public Task<GardenEntity?> GetById(long id)
    {
        return Set.FindAsync(id).AsTask();
    }

    public Task<IEnumerable<GardenEntity>> GetAll(OrderingCriteria criterium = OrderingCriteria.None, int index = 0,
        int count = 10)
    {
        IQueryable<GardenEntity> query = Set;

        query = criterium switch
        {
            OrderingCriteria.ByName => query.OrderBy(s => s.Name),
            OrderingCriteria.ByReverseName => query.OrderByDescending(s => s.Name),
            _ => query
        };

        return query.Skip(index * count)
            .Take(count)
            .ToListAsync()
            .ContinueWith(t => (IEnumerable<GardenEntity>)t.Result);
    }
}