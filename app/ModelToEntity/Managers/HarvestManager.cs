using System.Linq;
using System.Linq.Expressions;
using Contracts.Interfaces;
using Entities;
using Models;
using Services.Extensions;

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

    public async Task<IEnumerable<HarvestModel?>> GetAll(
        Expression<Func<HarvestModel, bool>>? filter = null,
        int index = 0,
        int count = 10,
        params string[] includeProperties)
    {
        var entities = await _repository.GetAll(null, index, count, includeProperties);

        var models = entities.ToModels();

        if (filter != null)
        {
            models = models.AsQueryable().Where(filter);
        }

        return models;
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
