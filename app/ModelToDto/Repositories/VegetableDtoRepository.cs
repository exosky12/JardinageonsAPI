using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using DTOs;
using Entities;
using Services.Extensions;
using Services.Managers;
using Shared.Enums;

namespace ModelToDto.Repositories;
public class VegetableDtoRepository : IVegetableRepository<VegetableDto>
{
    private VegetableManager _dbManager { get; set; }
    public VegetableDtoRepository(VegetableManager dbManager)
    {
        _dbManager = dbManager;
    }
    public Task<IEnumerable<VegetableDto>> GetAll(OrderingCriteria criteria = OrderingCriteria.None, int index = 0, int count = 10)
    {
        var vegetables = _dbManager.GetAll(criteria, index, count);
        return Task.FromResult(vegetables.Result.Select(vegetable => new VegetableDto
        {
            Id = vegetable.Id,
            Name = vegetable.Name,
            GerminationTime = vegetable.GerminationTime,
            Description = vegetable.Description,
            SowingStart = vegetable.SowingStart,
            SowingEnd = vegetable.SowingEnd,
            HarvestStart = vegetable.HarvestStart,
            HarvestEnd = vegetable.HarvestEnd,
        }));
    }

    public Task<IEnumerable<VegetableDto>> GetAll()
    {
        throw new NotImplementedException();
    }

    public async Task<VegetableDto?> GetById(long id)
    {
        var test = await _dbManager.GetById(id);
        return test == null ? null : new VegetableDto
        {
            Id = test.Id,
            Name = test.Name,
            GerminationTime = test.GerminationTime,
            Description = test.Description,
            SowingStart = test.SowingStart,
            SowingEnd = test.SowingEnd,
            HarvestStart = test.HarvestStart,
            HarvestEnd = test.HarvestEnd,

        };
    }

    public async Task<VegetableDto?> Create(VegetableDto entity)
    {
        var result = await _dbManager.Create(entity.ToEntity());
        return result?.ToDTO();
    }

    public async Task<VegetableDto?> Update(VegetableDto entity)
    {
        var result = await _dbManager.Update(entity.ToEntity());
        return result?.ToDTO();
    }

    public Task<bool> Delete(long id)
    {
        var result = _dbManager.Delete(id);
        return result;
    }
}

public interface IVegetableRepository<T>
{
    Task<IEnumerable<VegetableDto>> GetAll();
    Task<VegetableDto?> GetById(long id);
    Task<VegetableDto> Create(VegetableDto entity);
    Task<VegetableDto> Update(VegetableDto entity);
    Task<bool> Delete(long id);
}

