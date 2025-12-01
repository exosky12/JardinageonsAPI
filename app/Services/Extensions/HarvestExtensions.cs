using DTOs;
using Entities;
using Models;

namespace Services.Extensions;

public static class HarvestExtensions
{
    public static HarvestModel ToModel(this HarvestEntity entity)
        => new HarvestModel(
            entity.Id,
            entity.PlantId,
            entity.Date,
            entity.Quantity,
            entity.Description
        );

    public static HarvestModel ToModel(this HarvestDto dto)
        => new HarvestModel(
            dto.Id,
            dto.PlantId,
            dto.Date,
            dto.Quantity,
            dto.Description
        );

    public static IEnumerable<HarvestModel> ToModels(this IEnumerable<HarvestEntity?> entities)
        => entities
            .Where(e => e != null)
            .Select(e => e!.ToModel());

    public static HarvestEntity ToEntity(this HarvestModel model)
        => new HarvestEntity
        {
            Id = model.Id,
            PlantId = model.PlantId,
            Date = model.Date,
            Quantity = model.Quantity,
            Description = model.Description
        };

    public static HarvestEntity ToEntity(this HarvestDto dto)
        => new HarvestEntity
        {
            Id = dto.Id,
            PlantId = dto.PlantId,
            Date = dto.Date,
            Quantity = dto.Quantity,
            Description = dto.Description
        };

    public static IEnumerable<HarvestEntity> ToEntities(this IEnumerable<HarvestModel> models)
        => models.Select(m => m.ToEntity());

    public static HarvestDto ToDto(this HarvestModel model)
        => new HarvestDto
        {
            Id = model.Id,
            PlantId = model.PlantId,
            Date = model.Date,
            Quantity = model.Quantity,
            Description = model.Description
        };

    public static HarvestDto ToDto(this HarvestEntity entity)
        => new HarvestDto
        {
            Id = entity.Id,
            PlantId = entity.PlantId,
            Date = entity.Date,
            Quantity = entity.Quantity,
            Description = entity.Description
        };

    public static IEnumerable<HarvestDto> ToDtos(this IEnumerable<HarvestModel> models)
        => models.Select(m => m.ToDto());

    public static IEnumerable<HarvestDto> ToDtos(this IEnumerable<HarvestEntity?> entities)
        => entities
            .Where(e => e != null)
            .Select(e => e!.ToDto());
            
}
