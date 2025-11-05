using DTOs;
using Entities;
using EntityFramework.DbContexts;
using Microsoft.EntityFrameworkCore;
using Patterns.Interfaces;
using Services.Managers;
using Shared.Enums;

namespace Patterns.Repositories;

public class SeedDtoRepository: ISeedRepository<SeedDto>
{
    
    private SeedManager _dbManager { get; set; }

    public SeedDtoRepository(SeedManager dbManager)
    {
        _dbManager = dbManager;
    }

    public async Task<SeedDto?> GetById(long id)
    {
        var test = await _dbManager.GetById(id);
        return test == null ? null : new SeedDto
        {
            Id = test.Id,
            Name = test.Name,
            Quantity = test.Quantity,
            Germinationtime = test.Germinationtime,
            Description = test.Description,
            VegetableId = test.VegetableId,
            ExpiryDate = test.ExpiryDate
        };
    }

    public Task<IEnumerable<SeedDto>> GetAll(OrderingCriteria criterium = OrderingCriteria.None, int index = 0,
        int count = 10)
    {
        var seeds =  _dbManager.GetAll(criterium, index, count);
        return Task.FromResult(seeds.Result.Select(seed => new SeedDto 
        {
            Id = seed.Id,
            Name = seed.Name,
            Quantity = seed.Quantity,
            Germinationtime = seed.Germinationtime,
            Description = seed.Description,
            VegetableId = seed.VegetableId,
            ExpiryDate = seed.ExpiryDate
        }));
                
    }
}