// using System;
// using System.Collections.Generic;
// using System.Linq;
// using System.Text;
// using System.Threading.Tasks;
// using DTOs;
// using Entities;
// using Microsoft.EntityFrameworkCore;
// using Patterns.Interfaces;
// using Services.Managers;
// using Shared.Enums;
//
// namespace Patterns.Repositories;
// public class VegetableEntityRepository : IVegetableRepository<VegetableEntity>
// {
//     private VegetableManager _dbManager { get; set; }
//     public VegetableEntityRepository(VegetableManager dbManager)
//     {
//         _dbManager = dbManager;
//     }
//     public Task<IEnumerable<VegetableEntity>> GetAll(OrderingCriteria criteria = OrderingCriteria.None, int index = 0, int count = 10)
//     {
//         var vegetables = _dbManager.GetAll(criteria, index, count);
//         return Task.FromResult(vegetables.Result.AsEnumerable());
//     }
//
//     public async Task<VegetableEntity?> GetById(long id)
//     {
//         var test = await _dbManager.GetById(id);
//         return test;
//     }
//
//     public async Task<VegetableEntity?> Create(VegetableEntity entity)
//     {
//         var result = await _dbManager.Create(entity);
//         return result;
//     }
//
//     public async Task<VegetableEntity?> Update(VegetableEntity entity)
//     {
//         var result = await _dbManager.Update(entity);
//         return result;
//     }
//
//     public async Task<bool> Delete(long id)
//     {
//         var result = await _dbManager.Delete(id);
//         return result;
//     }
// }
//
