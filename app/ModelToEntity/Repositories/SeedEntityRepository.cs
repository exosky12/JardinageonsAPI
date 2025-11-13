using Contracts.Interfaces;
using Entities;
using EntityFramework.DbContexts;
using Microsoft.EntityFrameworkCore;
using ModelToEntity.Managers;
using Services.Managers;
using Shared.Enums;

namespace ModelToEntity.Repositories;

public class SeedEntityRepository: ISeedRepository<SeedEntity>
{
    private SeedManager _dbManager { get; set; }

    public SeedEntityRepository(SeedManager dbManager)
    {
        _dbManager = dbManager;
    }

    public async Task<SeedEntity?> GetById(long id)
    {
        var test = await _dbManager.GetById(id);
        return test;
    }

    public Task<IEnumerable<SeedEntity>> GetAll(OrderingCriteria criterium = OrderingCriteria.None, int index = 0,
        int count = 10)
    {
        var seeds =  _dbManager.GetAll(criterium, index, count);
        return Task.FromResult(seeds.Result.AsEnumerable());
    }
    
    public async Task<SeedEntity?> Create(SeedEntity dto)
    {
        var result = await _dbManager.Create(dto);
        return result;
    }

    public async Task<SeedEntity?> Update(SeedEntity dto)
    {
        var result = await _dbManager.Update(dto);
        return result;
    }

    public async Task<bool> Delete(long id)
    {
        var result = await _dbManager.Delete(id);
        return result;
    }
}