using Entities;
using EntityFramework.DbContexts;
using Microsoft.EntityFrameworkCore;
using Shared.Enums;

namespace ModelToEntity.Managers;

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
    
    public async Task<GardenEntity?> Create(GardenEntity entity)
    {
        var result = await _context.Gardens.AddAsync(entity);
        await _context.SaveChangesAsync();
        return result.Entity;
    }
    
    public async Task<GardenEntity?> Update(GardenEntity entity)
    {
        var existingEntity = await _context.Gardens.FindAsync(entity.Id);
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
        var entity = await _context.Gardens.FindAsync(id);
        if (entity == null)
        {
            return false;
        }

        _context.Gardens.Remove(entity);
        await _context.SaveChangesAsync();
        return true;
    }

    public void Dispose()
    {
        _context.Dispose();
    }
}
