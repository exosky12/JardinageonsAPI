using System.Linq.Expressions;
using Contracts.Interfaces;
using DTOs;
using Entities;
using Services.Extensions;

namespace ModelToDto.Repositories;

public class VegetableDtoRepository : IVegetableRepository<VegetableDto, VegetableDto>
{
    private IVegetableRepository<VegetableEntity, VegetableEntity> _repository { get; set; }

    public VegetableDtoRepository(IVegetableRepository<VegetableEntity, VegetableEntity> repository)
    {
        _repository = repository ?? throw new ArgumentNullException(nameof(repository));
    }

    public async Task<IEnumerable<VegetableDto?>> GetAll(
        Expression<Func<VegetableDto, bool>>? filter = null,
        int index = 0,
        int count = 10,
        params string[] includeProperties)
    {
        var entities = await _repository.GetAll(null, index, count, includeProperties);
        var dtos = entities
            .Where(e => e != null)
            .Select(e => e!.ToDTO());

        if (filter != null)
        {
            dtos = dtos.AsQueryable().Where(filter);
        }

        return dtos;
    }

    public async Task<VegetableDto?> GetById(object id)
    {
        return (await _repository.GetById(id))?.ToDTO();
    }

    public async Task<VegetableDto?> Create(VegetableDto dto)
    {
        return (await _repository.Create(dto.ToEntity()))?.ToDTO();
    }

    public async Task<VegetableDto?> Update(object id, VegetableDto dto)
    {
        return (await _repository.Update(id, dto.ToEntity()))?.ToDTO();
    }

    public async Task<bool> Delete(object id)
    {
        return await _repository.Delete(id);
    }
}
