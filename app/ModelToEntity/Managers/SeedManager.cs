using Contracts.Interfaces;
using Entities;
using Models;
using Services.Extensions;
using Shared.Utils;
using System.Linq;
using System.Linq.Expressions;

namespace ModelToEntity.Managers;

public class SeedManager : ISeedRepository<SeedModel, SeedModel>
{
    
    private ISeedRepository<SeedEntity, SeedEntity> _repository;

    public SeedManager(ISeedRepository<SeedEntity, SeedEntity> repo)
    {
        if(repo == null)
            throw new ArgumentNullException($"The repository can't be null to construct a {this.GetType()}");
        _repository = repo;
    }

    public async Task<SeedModel?> GetById(object id)
    {
        return (await _repository.GetById(id))?.ToModel();
    }

    public async Task<PagingResult<SeedModel>> GetAll(
        Expression<Func<SeedModel, bool>>? filter = null,
        int index = 0,
        int count = 10,
        params string[] includeProperties)
    {
        var entityResult = await _repository.GetAll(null, index, count, includeProperties);

        var models = entityResult.Items.ToModels().AsQueryable();

        if (filter != null)
        {
            models = models.AsQueryable().Where(filter);
        }

        return new PagingResult<SeedModel>
        {
            TotalCount = entityResult.TotalCount,
            PageIndex = entityResult.PageIndex,
            CountPerPage = entityResult.CountPerPage,
            Items = models.ToList()
        };
    }
    public async Task<SeedModel?> Create(SeedModel item)
    {
        return (await _repository.Create(item.ToEntity()))?.ToModel();
    }


    public async Task<SeedModel?> Update(object id, SeedModel item)
    {
        return (await _repository.Update(id, item.ToEntity()))?.ToModel();
    }

    
    public async Task<bool> Delete(object id)
    {
        return (await _repository.Delete(id));
    }
    
}
