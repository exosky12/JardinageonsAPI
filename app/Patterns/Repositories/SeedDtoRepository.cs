using DTOs;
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
        return test == null ? test!.ToDto() : null;
    }

    public Task<IEnumerable<SeedDto>> GetAll(OrderingCriteria criterium = OrderingCriteria.None, int index = 0,
        int count = 10)
    {
        var seeds =  _dbManager.GetAll(criterium, index, count);
        return Task.FromResult(seeds.Result.Select(seed => seed.ToDto()));
                
    }
}