using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Entities;
using EntityFramework.DbContexts;
using Microsoft.EntityFrameworkCore;
using Shared.Enums;

namespace Services.Managers;
public class VegetableManager : IDisposable
{
    private readonly JardinageonsDbContext _context;
    public VegetableManager(JardinageonsDbContext context)
    {
        _context = context;
        _context.Database.EnsureCreated();
    }

    public async Task<VegetableEntity?> GetById(long id) => await _context.Vegetables.FindAsync(id);

    public async Task<IEnumerable<VegetableEntity>> GetAll(OrderingCriteria criteria = OrderingCriteria.None, int index = 0, int count = 10)
    {
        IQueryable<VegetableEntity> query = _context.Vegetables;
        return await query.Skip(index * count)
            .Take(count)
            .ToListAsync();
    }
    public void Dispose()
    {
        _context.Dispose();
    }
}

