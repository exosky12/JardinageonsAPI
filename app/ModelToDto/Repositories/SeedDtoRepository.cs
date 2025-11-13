using Services.Extensions;

namespace ModelToDto.Repositories;
using Contracts.Interfaces;
using DTOs;
using ModelToEntity.Managers;
using Services.Extensions;
using Shared.Enums;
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
        return test?.ToModel().ToDto();
    }

    public Task<IEnumerable<SeedDto>> GetAll(OrderingCriteria criterium = OrderingCriteria.None, int index = 0,
        int count = 10)
    {
        var seeds =  _dbManager.GetAll(criterium, index, count);
        return Task.FromResult(seeds.Result.Select(seed => seed.ToModel().ToDto()));
    }
    
    public async Task<SeedDto?> Create(SeedDto dto)
    {
        var result = await _dbManager.Create(dto.ToModel().ToEntity());
        return result?.ToModel().ToDto();
    }

    public async Task<SeedDto?> Update(SeedDto dto)
    {
        var result = await _dbManager.Update(dto.ToModel().ToEntity());
        return result?.ToModel().ToDto();
    }

    public async Task<bool> Delete(long id)
    {
        var result = await _dbManager.Delete(id);
        return result;
    }
}