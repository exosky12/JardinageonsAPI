using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using DTOs;
using Entities;
using Models;

namespace Services.Extensions;
public static class VegetableExtension
{
    public static VegetableModel ToModel(this VegetableEntity entity)
        => new VegetableModel
        {
            Id = entity.Id,
            Name = entity.Name,
            GerminationTime = entity.GerminationTime,
            Description = entity.Description,
            SowingStart = entity.SowingStart,
            SowingEnd = entity.SowingEnd,
            HarvestStart = entity.HarvestStart,
            HarvestEnd = entity.HarvestEnd

        };
    public static IEnumerable<VegetableModel> ToModels(this IEnumerable<VegetableEntity> entities)
        => entities.Select(e => e.ToModel());

    public static VegetableEntity ToEntity(this VegetableDto dto)
        => new VegetableEntity
        {
            Id = dto.Id,
            Name = dto.Name,
            GerminationTime = dto.GerminationTime,
            Description = dto.Description,
            SowingStart = dto.SowingStart,
            SowingEnd = dto.SowingEnd,
            HarvestStart = dto.HarvestStart,
            HarvestEnd = dto.HarvestEnd
        };

    public static VegetableEntity ToEntity(this VegetableModel model)
        => new VegetableEntity
        {
            Id = model.Id,
            Name = model.Name,
            GerminationTime = model.GerminationTime,
            Description = model.Description,
            SowingStart = model.SowingStart,
            SowingEnd = model.SowingEnd,
            HarvestStart = model.HarvestStart,
            HarvestEnd = model.HarvestEnd
        };
    public static IEnumerable<VegetableEntity> ToEntities(this IEnumerable<VegetableModel> models)
        => models.Select(m => m.ToEntity());

    public static VegetableDto ToDTO(this VegetableEntity entity)
        => new VegetableDto
        {
            Id = entity.Id,
            Name = entity.Name,
            GerminationTime = entity.GerminationTime,
            Description = entity.Description,
            SowingStart = entity.SowingStart,
            SowingEnd = entity.SowingEnd,
            HarvestStart = entity.HarvestStart,
            HarvestEnd = entity.HarvestEnd
        };
    public static VegetableDto ToDTO(this VegetableModel model)
        => new VegetableDto
        {
            Id = model.Id,
            Name = model.Name,
            GerminationTime = model.GerminationTime,
            Description = model.Description,
            SowingStart = model.SowingStart,
            SowingEnd = model.SowingEnd,
            HarvestStart = model.HarvestStart,
            HarvestEnd = model.HarvestEnd
        };

    public static IEnumerable<VegetableDto> ToDTOs(this IEnumerable<VegetableModel> models)
        => models.Select(m => m.ToDTO());
}
