using Contracts.Interfaces;
using DTOs;
using Entities;
using Services.Extensions;
using Shared.Utils;
using System.Linq.Expressions;
using Shared.Enums;

namespace ModelToDto.Repositories;

public class SeedService : ISeedRepository<SeedDto>
{
    private ISeedRepository<SeedEntity> _repository { get; set; }
    
    public SeedService(ISeedRepository<SeedEntity> repository)
    {
        _repository = repository ?? throw new ArgumentNullException(nameof(repository));
    }


    public async Task<SeedDto?> GetById(object id)
    {
        return (await _repository.GetById(id))?.ToDto();
    }

    public async Task<PagingResult<SeedDto>> GetAll(OrderingCriteria criterium = OrderingCriteria.None, int index = 0, int count = 10){
        return (await _repository.GetAll(criterium, index, count))
        .ToPagingModels()
        .ToPagingDtos();
        
    }


    public async Task<SeedDto?> Create(SeedDto item)
    {
        return (await _repository.Create(item.ToEntity()))?.ToDto();
    }

    public async Task<SeedDto?> Update(object id, SeedDto item)
    {
        return (await _repository.Update(id, item.ToEntity()))?.ToDto();
    }

    public async Task<bool> Delete(object id)
    {
        return (await _repository.Delete(id));
    }
}