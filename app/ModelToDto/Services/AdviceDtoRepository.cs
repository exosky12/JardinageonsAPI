using System.Linq;
using System.Linq.Expressions;
using Contracts.Interfaces;
using DTOs;
using Entities;
using Services.Extensions;
using Shared.Utils;

namespace ModelToDto.Repositories;

public class AdviceDtoRepository : IAdviceRepository<AdviceDto, AdviceDto>
{
    private IAdviceRepository<AdviceEntity, AdviceEntity> _repository { get; set; }

    public AdviceDtoRepository(IAdviceRepository<AdviceEntity, AdviceEntity> repository)
    {
        _repository = repository ?? throw new ArgumentNullException(nameof(repository));
    }

    public async Task<AdviceDto?> GetById(object id)
    {
        return (await _repository.GetById(id))?.ToDto();
    }

    public async Task<PagingResult<AdviceDto>> GetAll(
        Expression<Func<AdviceDto, bool>>? filter = null,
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

        return new PagingResult<AdviceDto>
        {
            TotalCount = entities.TotalCount,
            PageIndex = entities.PageIndex,
            CountPerPage = entities.CountPerPage,
            Items = dtoItems.ToList()
        };
    }

    public async Task<AdviceDto?> Create(AdviceDto dto)
    {
        return (await _repository.Create(dto.ToEntity()))?.ToDto();
    }

    public async Task<AdviceDto?> Update(object id, AdviceDto dto)
    {
        return (await _repository.Update(id, dto.ToEntity()))?.ToDto();
    }

    public async Task<bool> Delete(object id)
    {
        return await _repository.Delete(id);
    }
}
