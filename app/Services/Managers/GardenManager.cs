using Entities;
using EntityFramework.DbContexts;
using Microsoft.EntityFrameworkCore;
using Shared;
using Shared.Enums;
using Stub;

namespace Services.Managers;

public class GardenManager : IDisposable 
{
    private readonly JardinageonsDbContext _context;

    public GardenManager(JardinageonsDbContext context)
    {
        _context = context;
        _context.Database.EnsureCreated();
    }

    public async Task<GardenEntity?> GetById(long id)
        => await _context.Gardens.FindAsync(id);

    public async Task<IEnumerable<GardenEntity>> GetAll(OrderingCriteria criterium = OrderingCriteria.None, int index = 0, int count = 10)
    {
        IQueryable<GardenEntity> query = _context.Gardens;
        return await query.Skip(index * count)
            .Take(count)
            .ToListAsync();
    }

    public void Dispose()
    {
        _context.Dispose();
    }
}
