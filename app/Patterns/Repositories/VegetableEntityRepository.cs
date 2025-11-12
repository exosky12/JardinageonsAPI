using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using DTOs;
using Entities;
using Microsoft.EntityFrameworkCore;
using Patterns.Interfaces;
using Shared.Enums;

namespace Patterns.Repositories;
public class VegetableEntityRepository : IVegetableRepository<VegetableEntity>
{
    private DbContext Context { get; set; }
    private DbSet<VegetableEntity> Set { get; set; }
    public VegetableEntityRepository(DbContext context)
    {
        Context = context;
        Set = Context.Set<VegetableEntity>();
    }
    public Task<IEnumerable<VegetableEntity>> GetAll(OrderingCriteria criteria = OrderingCriteria.None, int index = 0, int count = 10)
    {
        IQueryable<VegetableEntity> query = Set;
        query = criteria switch
        {
            OrderingCriteria.ByName => query.OrderBy(x => x.Name),
            OrderingCriteria.ByReverseName => query.OrderByDescending(x => x.Name),
            _ => query
        };

        return query.Skip(index * count)
            .Take(count)
            .ToListAsync()
            .ContinueWith(t => (IEnumerable<VegetableEntity>)t.Result);
    }

    public Task<VegetableEntity?> GetById(long id)
    {
        return Set.FindAsync(id).AsTask();
    }

    public Task<VegetableEntity?> Create(VegetableEntity entity)
    {
        throw new NotImplementedException();
    }

    public Task<VegetableEntity?> Update(VegetableEntity entity)
    {
        throw new NotImplementedException();
    }

    public Task<bool> Delete(long id)
    {
        throw new NotImplementedException();
    }
}

