using Entities;
using EntityFramework.DbContexts;
using Microsoft.EntityFrameworkCore;
using Shared;
using Shared.Enums;
using Stub;

namespace Services.Managers;

public class AdviceManager : IDisposable 
{
    private readonly JardinageonsDbContext _context;

    public AdviceManager(JardinageonsDbContext context)
    {
        _context = context;
        _context.Database.EnsureCreated();
    }

    public async Task<AdviceEntity?> GetById(long id)
        => await _context.Advices.FindAsync(id);

    public async Task<IEnumerable<AdviceEntity>> GetAll(OrderingCriteria criterium = OrderingCriteria.None, int index = 0, int count = 10)
    {
        IQueryable<AdviceEntity> query = _context.Advices;
        return await query.Skip(index * count)
            .Take(count)
            .ToListAsync();
    }

    public void Dispose()
    {
        _context.Dispose();
    }
}
