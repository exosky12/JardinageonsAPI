using System.Linq.Expressions;
using Entities;
using Microsoft.EntityFrameworkCore;
using Shared.Enums;
using Shared.Interfaces;
using Shared.Utils;

namespace Services;

public class GenericRepository<TEntity> : IGenericRepository<TEntity> where TEntity : class
{
    protected DbContext Context { get; private set; }
    protected DbSet<TEntity> Set { get; private set; }

    protected GenericRepository(DbContext context)
    {
        Context = context;
        Set = Context.Set<TEntity>();
    }

    public virtual async Task<TEntity?> GetById(object seedId)
        => await Set.FindAsync(seedId);

    
    public virtual PagingResult<TEntity> GetItems(Expression<Func<TEntity, bool>>? filter = null, 
        int index = 0, int count = 10, 
        params string[] includeProperties)
        => GetItems(filter, null, index, count, includeProperties);

    public virtual PagingResult<TEntity> GetItems(Func<IQueryable<TEntity>, IQueryable<TEntity>>? orderBy = null, 
        int index = 0, int count = 10, 
        params string[] includeProperties)
        => GetItems(null, orderBy, index, count, includeProperties);

    public virtual PagingResult<TEntity> GetItems(int index = 0, int count = 10, 
        params string[] includeProperties)
        => GetItems(null, null, index, count, includeProperties);
    
    public virtual PagingResult<TEntity> GetItems(Expression<Func<TEntity, bool>>? filter = null, 
        Func<IQueryable<TEntity>, IQueryable<TEntity>>? orderBy = null, 
        int index = 0, int count = 10, 
        params string[] includeProperties)
    {
        IQueryable<TEntity> query = Set;
        if(filter != null)
        {
            query = query.Where(filter);
        }
        foreach(string includeProperty in includeProperties)
        {
            query = query.Include(includeProperty);
        }
        long totalCount = query.LongCount();
        if(orderBy != null)
        {
            query = orderBy(query);
        }
        return new PagingResult<TEntity>{
            TotalCount = totalCount, PageIndex = index, CountPerPage = count,
            Items = query.Skip(index*count)
                .Take(count)
                .ToList()
        };
    }

    public async Task<PagingResult<TEntity>> GetAll(
    Expression<Func<TEntity, bool>>? filter = null,
    int index = 0,
    int count = 10,
    params string[] includeProperties)
    {
        IQueryable<TEntity> query = Set;

        if (filter != null)
            query = query.Where(filter);

        foreach (string includeProperty in includeProperties)
            query = query.Include(includeProperty);

        long totalCount = await query.LongCountAsync();
        var items = await query
            .Skip(index * count)
            .Take(count)
            .ToListAsync();

        return new PagingResult<TEntity>
        {
            TotalCount = totalCount,
            PageIndex = index,
            CountPerPage = count,
            Items = items
        };
    }
    
    
    public virtual async Task<TEntity?> Create(TEntity entity)
    {
        var keyName = Context.Model.FindEntityType(typeof(TEntity))?.FindPrimaryKey()?.Properties[0].Name;
        var keyValue = typeof(TEntity).GetProperty(keyName!)!.GetValue(entity);

        var exists = await Set.FindAsync(keyValue);
        if (exists != null)
            return null;

        var result = await Set.AddAsync(entity);
        await Context.SaveChangesAsync();
        return result.Entity;
    }

    public virtual async Task Create(params TEntity[] entities)
    {
        await Set.AddRangeAsync(entities);
        await Context.SaveChangesAsync();
    }
    
    public virtual async Task<bool> Delete(object id)
    {
        var entity = await Set.FindAsync(id);
        if (entity == null) return false;

        if (Context.Entry(entity).State == EntityState.Detached)
            Set.Attach(entity);

        Set.Remove(entity);
        await Context.SaveChangesAsync();
        return true;
    }

    public virtual async Task<TEntity?> Update(object id, TEntity item)
    {
        var originalEntity = await Set.FindAsync(id);
        if (originalEntity == null) return null;

        var entry = Context.Entry(originalEntity);
        var keyName = entry.Metadata.FindPrimaryKey()?.Properties[0]?.Name;

        var values = typeof(TEntity).GetProperties()
            .Where(p => p.CanWrite && p.Name != keyName)
            .ToDictionary(p => p.Name, p => p.GetValue(item));

        entry.CurrentValues.SetValues(values);
        entry.State = EntityState.Modified;

        await Context.SaveChangesAsync();
        return originalEntity;
    }


    public async Task RejectChangesAsync()
    {
        foreach (var entry in Context.ChangeTracker.Entries()
                     .Where(e => e.State != EntityState.Unchanged))
        {
            switch (entry.State)
            {
                case EntityState.Added:
                    entry.State = EntityState.Detached;
                    break;
                case EntityState.Modified:
                case EntityState.Deleted:
                    await entry.ReloadAsync();
                    break;
            }
        }
    }

    public async Task<int> SaveChangesAsync()
    {
        var result = await Context.SaveChangesAsync();
        foreach (var entity in Context.ChangeTracker.Entries()
                     .Where(e => e.State != EntityState.Detached))
        {
            entity.State = EntityState.Detached;
        }

        return result;
    }
}
