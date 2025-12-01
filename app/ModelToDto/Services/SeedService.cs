using Contracts.Interfaces;
using DTOs;
using Entities;
using Services.Extensions;
using Shared.Utils;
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

    public async Task<PagingResult<SeedDto>> GetAll(
        Expression<Func<SeedDto, bool>>? filter = null,
        int index = 0,
        int count = 10,
        params string[] includeProperties)
    {
        var pagedEntities = await _repository.GetAll(null, index, count, includeProperties);

        var dtoItems = pagedEntities.Items.ToDtos().AsQueryable();

        if (filter != null)
        {
            dtoItems = dtoItems.Where(filter);
        }

        return new PagingResult<SeedDto>
        {
            TotalCount = pagedEntities.TotalCount,
            PageIndex = pagedEntities.PageIndex,
            CountPerPage = pagedEntities.CountPerPage,
            Items = dtoItems.ToList()
        };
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
