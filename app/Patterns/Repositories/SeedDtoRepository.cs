using DTOs;
using Entities;
using Patterns.Interfaces;
using Services.Extensions;
using Services.Managers;
using Shared.Enums;

namespace Patterns.Repositories;

public class SeedDtoRepository: ISeedRepository<SeedDto>
{
    private SeedManager _dbManager { get; set; }

    public SeedDtoRepository(SeedManager dbManager)
    {
        _dbManager = dbManager;
    }

    public async Task<SeedDto?> GetById(long id)
    {
        var test = await _dbManager.GetById(id);
        return test?.ToDto();
    }

    public Task<IEnumerable<SeedDto>> GetAll(OrderingCriteria criterium = OrderingCriteria.None, int index = 0,
        int count = 10)
    {
        var seeds =  _dbManager.GetAll(criterium, index, count);
        return Task.FromResult(seeds.Result.Select(seed => seed.ToDto()));
    }
    
    public async Task<SeedDto?> Create(SeedDto entity)
    {
        var result = await _dbManager.Create(entity.ToEntity());
        return result?.ToDto();
    }

    public async Task<SeedDto?> Update(SeedDto entity)
    {
        var result = await _dbManager.Update(entity.ToEntity());
        return result?.ToDto();
    }

    public async Task<bool> Delete(long id)
    {
        var result = await _dbManager.Delete(id);
        return result;
    }
}