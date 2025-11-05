using Models;
using Services.Interfaces;

namespace Services.Services;

public class HarvestService : //IGenericService<HarvestModel>
{
    public async <HarvestModel?> GetById(long id)
    {
        throw new NotImplementedException();
    }

    public Task<IEnumerable<HarvestModel>> GetAll();
}