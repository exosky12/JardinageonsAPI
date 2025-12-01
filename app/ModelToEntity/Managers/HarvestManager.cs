using System.Linq;
using System.Linq;
using System.Linq.Expressions;
using Contracts.Interfaces;
using Entities;
using Models;
using Services.Extensions;
using Shared.Utils;

namespace ModelToEntity.Managers;

public class HarvestManager : IHarvestRepository<HarvestModel, HarvestModel>
{
    private readonly IHarvestRepository<HarvestEntity, HarvestEntity> _repository;

    public HarvestManager(IHarvestRepository<HarvestEntity, HarvestEntity> repository)
    {
        _repository = repository ?? throw new ArgumentNullException(nameof(repository));
    }

    public async Task<HarvestModel?> GetById(object id)
    {
        return (await _repository.GetById(id))?.ToModel();
    }

    public async Task<PagingResult<HarvestModel>> GetAll(
        Expression<Func<HarvestModel, bool>>? filter = null,
        int index = 0,
        int count = 10,
        params string[] includeProperties)
    {
        var entities = await _repository.GetAll(null, index, count, includeProperties);

        var models = entities.Items.ToModels().AsQueryable();

        if (filter != null)
        {
            models = models.AsQueryable().Where(filter);
        }

        return new PagingResult<HarvestModel>
        {
            TotalCount = entities.TotalCount,
            PageIndex = entities.PageIndex,
            CountPerPage = entities.CountPerPage,
            Items = models.ToList()
        };
    }

    public async Task<HarvestModel?> Create(HarvestModel item)
    {
        return (await _repository.Create(item.ToEntity()))?.ToModel();
    }

    public async Task<HarvestModel?> Update(object id, HarvestModel item)
    {
        return (await _repository.Update(id, item.ToEntity()))?.ToModel();
    }

    public async Task<bool> Delete(object id)
    {
        return await _repository.Delete(id);
    }
}
