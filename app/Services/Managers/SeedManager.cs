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
    
    public async Task<SeedEntity?> Create(SeedEntity entity)
    {
        var result = await _context.Seeds.AddAsync(entity);
        await _context.SaveChangesAsync();
        return result.Entity;
    }
    
    public async Task<SeedEntity?> Update(SeedEntity entity)
    {
        var existingEntity = await _context.Seeds.FindAsync(entity.Id);
        if (existingEntity == null)
        {
            return null;
        }

        _context.Entry(existingEntity).CurrentValues.SetValues(entity);
        await _context.SaveChangesAsync();
        return existingEntity;
    }
    
    public async Task<bool> Delete(long id)
    {
        var entity = await _context.Seeds.FindAsync(id);
        if (entity == null)
        {
            return false;
        }

        _context.Seeds.Remove(entity);
        await _context.SaveChangesAsync();
        return true;
    }

    public void Dispose()
    {
        _context.Dispose();
    }
}
