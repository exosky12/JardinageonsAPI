// using System;
// using System.Collections.Generic;
// using System.Linq;
// using System.Text;
// using System.Threading.Tasks;
// using Entities;
// using EntityFramework.DbContexts;
// using Microsoft.EntityFrameworkCore;
// using Shared.Enums;
//
// namespace Services.Managers;
// public class VegetableManager : IDisposable
// {
//     private readonly JardinageonsDbContext _context;
//     public VegetableManager(JardinageonsDbContext context)
//     {
//         _context = context;
//         _context.Database.EnsureCreated();
//     }
//
//     public async Task<VegetableEntity?> GetById(long id) => await _context.Vegetables.FindAsync(id);
//
//     public async Task<IEnumerable<VegetableEntity>> GetAll(OrderingCriteria criteria = OrderingCriteria.None, int index = 0, int count = 10)
//     {
//         IQueryable<VegetableEntity> query = _context.Vegetables;
//         return await query.Skip(index * count)
//             .Take(count)
//             .ToListAsync();
//     }
//
//     public async Task<VegetableEntity?> Create(VegetableEntity entity)
//     {
//         var result = await _context.Vegetables.AddAsync(entity);
//         await _context.SaveChangesAsync();
//         return result.Entity;
//     }
//
//     public async Task<VegetableEntity?> Update(VegetableEntity entity)
//     {
//         var existingEntity = await _context.Vegetables.FindAsync(entity.Id);
//         if (existingEntity == null)
//         {
//             return null;
//         }
//         _context.Entry(existingEntity).CurrentValues.SetValues(entity);
//         await _context.SaveChangesAsync();
//         return existingEntity;
//     }
//
//     public async Task<bool> Delete(long id)
//     {
//         var entity = await _context.Vegetables.FindAsync(id);
//         if (entity == null)
//         {
//             return false;
//         }
//         _context.Vegetables.Remove(entity);
//         await _context.SaveChangesAsync();
//         return true;
//     }
//     public void Dispose()
//     {
//         _context.Dispose();
//     }
// }
//
