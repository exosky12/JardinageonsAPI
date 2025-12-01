using Contracts.Interfaces;
using DTOs;
using Entities;
using Services.Extensions;
using System.Linq;
using System.Linq.Expressions;

namespace ModelToDto.Repositories;

public class SeedService : ISeedRepository<SeedDto, SeedDto>
{
    private ISeedRepository<SeedEntity, SeedEntity> _repository { get; set; }
    
    public SeedService(ISeedRepository<SeedEntity, SeedEntity> repository)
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

        var dtoItems = entities.ToDtos().AsQueryable();

        if (filter != null)
        {
            dtoItems = dtoItems.Where(filter);
        }

        return dtoItems;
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
