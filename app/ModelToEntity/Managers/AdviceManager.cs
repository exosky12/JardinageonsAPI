using Entities;
using Microsoft.EntityFrameworkCore;

namespace ModelToEntity.Managers;
using EntityFramework.DbContexts;
using Shared.Enums;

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
    public async Task<AdviceEntity?> Create(AdviceEntity entity)
    {
        var result = await _context.Advices.AddAsync(entity);
        await _context.SaveChangesAsync();
        return result.Entity;
    }
    
    public async Task<AdviceEntity?> Update(AdviceEntity entity)
    {
        var existingEntity = await _context.Advices.FindAsync(entity.Id);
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
        var entity = await _context.Advices.FindAsync(id);
        if (entity == null)
        {
            return false;
        }

        _context.Advices.Remove(entity);
        await _context.SaveChangesAsync();
        return true;
    }

    public void Dispose()
    {
        _context.Dispose();
    }
}
