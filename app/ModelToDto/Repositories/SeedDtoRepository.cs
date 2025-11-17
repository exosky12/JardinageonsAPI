using System.Linq.Expressions;
using Contracts.Interfaces;
using DTOs;
using Entities;
using Services.Extensions;

namespace ModelToDto.Repositories;

public class SeedDtoRepository : ISeedRepository<SeedDto>
{
    private ISeedRepository<SeedEntity> _repository { get; set; }
    
    public SeedDtoRepository(ISeedRepository<SeedEntity> repository)
    {
        _repository = repository ?? throw new ArgumentNullException(nameof(repository));
    }


    public async Task<SeedDto?> GetById(object id)
    {
        return (await _repository.GetById(id))?.ToDto();
    }

    public async Task<IEnumerable<SeedDto?>> GetAll(
        Expression<Func<SeedDto, bool>>? filter = null,
        int index = 0,
        int count = 10,
        params string[] includeProperties)
    {
        var entities = await _repository.GetAll(null, index, count, includeProperties);

        var dtos = entities.ToDtos();

        if (filter != null)
        {
            dtos = dtos.AsQueryable().Where(filter);
        }

        return dtos;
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