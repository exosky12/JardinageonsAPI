using Models;
using Services.Interfaces;
using Services.Managers;
using Services.Extensions;
using Shared.Enums;

namespace Services.Services;

public class SeedService : IGenericService<SeedModel>, IDisposable
{
    private readonly SeedManager _dbManager;

    public SeedService(SeedManager dbManager)
    {
        _dbManager = dbManager;
    }

    public async Task<SeedModel?> GetById(long id)
    {
        var entity = await _dbManager.GetById(id);
        return entity?.ToModel();
    }

    public async Task<IEnumerable<SeedModel>> GetAll(OrderingCriteria criterium = OrderingCriteria.None, int index = 0, int count = 10)
    {
        var entities = await _dbManager.GetAll(criterium, index, count);
        return entities.ToModels();
    }

    public void Dispose() => _dbManager.Dispose();
}