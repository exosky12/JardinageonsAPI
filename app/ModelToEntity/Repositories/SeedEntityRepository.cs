using Entities;
using Microsoft.EntityFrameworkCore;
using Shared.Enums;

namespace ModelToEntity.Repositories;

public class SeedEntityRepository
{
    private DbContext Context { get; set; }
    private DbSet<SeedEntity> Set { get; set; }

    public SeedEntityRepository(DbContext context)
    {
        Context = context;
        Set = Context.Set<SeedEntity>();
    }

    public Task<SeedEntity?> GetById(long id)
    {
        return Set.FindAsync(id).AsTask();
    }

    public Task<IEnumerable<SeedEntity>> GetAll(OrderingCriteria criterium = OrderingCriteria.None, int index = 0,
        int count = 10)
    {
        IQueryable<SeedEntity> query = Set;

        query = criterium switch
        {
            OrderingCriteria.ByName => query.OrderBy(s => s.Name),
            OrderingCriteria.ByReverseName => query.OrderByDescending(s => s.Name),
            _ => query
        };

        return query.Skip(index * count)
            .Take(count)
            .ToListAsync()
            .ContinueWith(t => (IEnumerable<SeedEntity>)t.Result);
    }
}