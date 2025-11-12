namespace ModelToDto.Repositories;
using Contracts.Interfaces;
using DTOs;
using ModelToEntity.Managers;
using Shared.Enums;
public class GardenDtoRepository: IGardenRepository<GardenDto>
{
    
    private GardenManager _dbManager { get; set; }

    public GardenDtoRepository(GardenManager dbManager)
    {
        _dbManager = dbManager;
    }

    public async Task<GardenDto?> GetById(long id)
    {
        var test = await _dbManager.GetById(id);
        return test == null ? null : new GardenDto
		{
			Id = test.Id,
			Name = test.Name,
			Canvas_JSON = test.Canvas_JSON

		};
    }

    public Task<IEnumerable<GardenDto>> GetAll(OrderingCriteria criterium = OrderingCriteria.None, int index = 0,
        int count = 10)
    {
        var gardens =  _dbManager.GetAll(criterium, index, count);
        return Task.FromResult(gardens.Result.Select(garden => new GardenDto
		{
			Id = garden.Id,
			Name = garden.Name,
			Canvas_JSON = garden.Canvas_JSON


		}));
                
    }
}