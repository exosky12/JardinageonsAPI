using Contracts.Interfaces;
using Entities;
using Models;
using Services;
using Services.Extensions;
using Shared.Utils;
using Shared.Enums;
using System.Linq;
using System.Linq.Expressions;

namespace ModelToEntity.Managers;

public class SeedManager : ISeedRepository<SeedModel>
{
    
    private ISeedRepository<SeedEntity> _repository;

    public SeedManager(ISeedRepository<SeedEntity> repo)
    {
        if(repo == null)
            throw new ArgumentNullException($"The repository can't be null to construct a {this.GetType()}");
        _repository = repo;
    }


    public async Task<PagingResult<SeedModel>> GetAll(
        Expression<Func<SeedModel, bool>>? filter = null,
        int index = 0,
        int count = 10,
        params string[] includeProperties)
    {
        var entityResult = await _repository.GetAll(null, index, count, includeProperties);

        var modelItems = entityResult.Items.ToModels().AsQueryable();
        if (filter != null)
            modelItems = modelItems.Where(filter);

        return new PagingResult<SeedModel>
        {
            TotalCount = entityResult.TotalCount,
            PageIndex = entityResult.PageIndex,
            CountPerPage = entityResult.CountPerPage,
            Items = modelItems.ToList()
        };
    }

    public async Task<PagingResult<SeedModel>> GetAll(OrderingCriteria criterium = OrderingCriteria.None, int index = 0, int count = 10)
    {
        var entityResult = await _repository.GetAll(criterium, index, count);
        return new PagingResult<SeedModel>
        {
            TotalCount = entityResult.TotalCount,
            PageIndex = entityResult.PageIndex,
            CountPerPage = entityResult.CountPerPage,
            Items = entityResult.Items.ToModels().ToList()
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
    
    public async Task<SeedModel?> GetById(object id)
    {
        return (await _repository.GetById(id))?.ToModel();
    }
}
