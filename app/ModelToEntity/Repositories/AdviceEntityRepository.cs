using Entities;
using Microsoft.EntityFrameworkCore;
using Shared.Enums;

namespace ModelToEntity.Repositories;

public class AdviceEntityRepository
{
    private DbContext Context { get; set; }
    private DbSet<AdviceEntity> Set { get; set; }

    public AdviceEntityRepository(DbContext context)
    {
        Context = context;
        Set = Context.Set<AdviceEntity>();
    }

    public Task<AdviceEntity?> GetById(long id)
    {
        return Set.FindAsync(id).AsTask();
    }

    public Task<IEnumerable<AdviceEntity>> GetAll(OrderingCriteria criterium = OrderingCriteria.None, int index = 0,
        int count = 10)
    {
        IQueryable<AdviceEntity> query = Set;

        query = criterium switch
        {
            OrderingCriteria.ByName => query.OrderBy(s => s.Month),
            OrderingCriteria.ByReverseName => query.OrderByDescending(s => s.Month),
            _ => query
        };

        return query.Skip(index * count)
            .Take(count)
            .ToListAsync()
            .ContinueWith(t => (IEnumerable<AdviceEntity>)t.Result);
    }
}