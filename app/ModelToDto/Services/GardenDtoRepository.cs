using System.Linq.Expressions;
using Contracts.Interfaces;
using DTOs;
using Entities;
using Services.Extensions;

namespace ModelToDto.Repositories;

public class GardenDtoRepository : IGardenRepository<GardenDto, GardenDto>
{
    private IGardenRepository<GardenEntity, GardenEntity> _repository { get; set; }

    public GardenDtoRepository(IGardenRepository<GardenEntity, GardenEntity> repository)
    {
        _repository = repository ?? throw new ArgumentNullException(nameof(repository));
    }

    public async Task<GardenDto?> GetById(object id)
    {
        return (await _repository.GetById(id))?.ToDto();
    }

    public async Task<IEnumerable<GardenDto?>> GetAll(
        Expression<Func<GardenDto, bool>>? filter = null,
        int index = 0,
        int count = 10,
        params string[] includeProperties)
    {
        var entities = await _repository.GetAll(null, index, count, includeProperties);
        var dtos = entities
            .Where(e => e != null)
            .Select(e => e!.ToDto());

        if (filter != null)
        {
            dtos = dtos.AsQueryable().Where(filter);
        }

        return dtos;
    }

    public async Task<GardenDto?> Create(GardenDto dto)
    {
        return (await _repository.Create(dto.ToEntity()))?.ToDto();
    }

    public async Task<GardenDto?> Update(object id, GardenDto dto)
    {
        return (await _repository.Update(id, dto.ToEntity()))?.ToDto();
    }

    public async Task<bool> Delete(object id)
    {
        return await _repository.Delete(id);
    }
}
