using Entities;
using EntityFramework.DbContexts;
using Microsoft.EntityFrameworkCore;
using Shared.Enums;

namespace Services.Managers;

public class SeedManager : IDisposable
{
    private readonly JardinageonsDbContext _context;

    public SeedManager(JardinageonsDbContext context)
    {
        _context = context;
        _context.Database.EnsureCreated();
    }

    private static readonly Dictionary<OrderingCriteria, Func<IQueryable<SeedEntity>, IQueryable<SeedEntity>>> _orderingFactory =
        new()
        {
            [OrderingCriteria.None] = q => q,
            [OrderingCriteria.ByName] = q => q.OrderBy(s => s.Name),
            [OrderingCriteria.ByReverseName] = q => q.OrderByDescending(s => s.Name)
        };

    public async Task<SeedEntity?> GetById(long id)
        => await _context.Seeds.FindAsync(id);

    public async Task<IEnumerable<SeedEntity>> GetAll(OrderingCriteria criterium = OrderingCriteria.None, int index = 0, int count = 10)
    {
        IQueryable<SeedEntity> query = _context.Seeds;
        query = _orderingFactory[criterium](query);
        return await query.Skip(index * count)
            .Take(count)
            .ToListAsync();
    }

    public void Dispose()
    {
        _context.Dispose();
    }
}