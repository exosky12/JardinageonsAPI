using DTOs;
using Entities;
using Models;

namespace Services.Extensions;

public static class HarvestExtensions
{
    public static HarvestModel ToModel(this HarvestEntity entity)
        => new HarvestModel(
            entity.Id,
            entity.HarvestTime,
            entity.Quantity,
            entity.VegetableId
        );
    
    public static IEnumerable<HarvestModel> ToModels(this IEnumerable<HarvestEntity> entities)
        => entities.Select(e => e.ToModel());

    public static HarvestEntity ToEntity(this HarvestModel model)
        => new HarvestEntity
        {
            Id = model.Id,
            HarvestTime = model.HarvestTime,
            Quantity = model.Quantity,
            VegetableId = model.VegetableId
        };
    
    public static IEnumerable<HarvestEntity> ToEntities(this IEnumerable<HarvestModel> models)
        => models.Select(m => m.ToEntity());
    
    public static HarvestDto toDto (this HarvestModel model)
        => new HarvestDto
        {
            Id = model.Id,
            HarvestTime = model.HarvestTime,
            Quantity = model.Quantity,
            VegetableId = model.VegetableId
        };
    public static IEnumerable<HarvestDto> ToDtos (this IEnumerable<HarvestModel> models)
        => models.Select(m => m.toDto());
            
}