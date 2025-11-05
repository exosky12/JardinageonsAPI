using Entities;
using EntityFramework.DbContexts;
using Microsoft.EntityFrameworkCore;
using Shared;
using Shared.Enums;
using Stub;

namespace Services.Managers;

// public class SeedManager : ISeedRepository<SeedEntity>, IDisposable 
public class SeedManager : IDisposable 
{
    private readonly JardinageonsDbContext _context;

    public SeedManager(JardinageonsDbContext context)
    {
        _context = context;
        _context.Database.EnsureCreated();
    }

    public async Task<SeedEntity?> GetById(long id)
        => await _context.Seeds.FindAsync(id);

    public async Task<IEnumerable<SeedEntity>> GetAll(OrderingCriteria criterium = OrderingCriteria.None, int index = 0, int count = 10)
    {
        IQueryable<SeedEntity> query = _context.Seeds;
        return await query.Skip(index * count)
            .Take(count)
            .ToListAsync();
    }

    public void Dispose()
    {
        _context.Dispose();
    }
}
