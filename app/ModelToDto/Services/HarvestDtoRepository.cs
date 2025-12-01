using System.Linq;
using System.Linq.Expressions;
using Contracts.Interfaces;
using DTOs;
using Entities;
using Services.Extensions;
using Shared.Utils;

namespace ModelToDto.Repositories;

public class HarvestDtoRepository : IHarvestRepository<HarvestDto, HarvestDto>
{
    private IHarvestRepository<HarvestEntity, HarvestEntity> _repository { get; }

    public HarvestDtoRepository(IHarvestRepository<HarvestEntity, HarvestEntity> repository)
    {
        _repository = repository ?? throw new ArgumentNullException(nameof(repository));
    }

    public async Task<HarvestDto?> GetById(object id)
    {
        return (await _repository.GetById(id))?.ToDto();
    }

    public async Task<PagingResult<HarvestDto>> GetAll(
        Expression<Func<HarvestDto, bool>>? filter = null,
        int index = 0,
        int count = 10,
        params string[] includeProperties)
    {
        var entities = await _repository.GetAll(null, index, count, includeProperties);
        var dtoItems = entities.Items
            .Where(e => e != null)
            .Select(e => e!.ToDto())
            .AsQueryable();

        if (filter != null)
        {
            dtoItems = dtoItems.Where(filter);
        }

        return new PagingResult<HarvestDto>
        {
            TotalCount = entities.TotalCount,
            PageIndex = entities.PageIndex,
            CountPerPage = entities.CountPerPage,
            Items = dtoItems.ToList()
        };
    }

    public async Task<HarvestDto?> Create(HarvestDto dto)
    {
        return (await _repository.Create(dto.ToEntity()))?.ToDto();
    }

    public async Task<HarvestDto?> Update(object id, HarvestDto dto)
    {
        return (await _repository.Update(id, dto.ToEntity()))?.ToDto();
    }

    public async Task<bool> Delete(object id)
    {
        return await _repository.Delete(id);
    }
}
