using Entities;
using Models;
using DTOs;

namespace Services.Extensions
{
    public static class SeedExtensions
    {
        public static SeedModel ToModel(this SeedEntity entity)
            => new SeedModel
            {
                Id = entity.Id,
                Name = entity.Name,
                Quantity = entity.Quantity,
                GerminationTime = entity.GerminationTime,
                Description = entity.Description,
                VegetableId = entity.VegetableId,
                ExpiryDate = entity.ExpiryDate
            };
        
        public static SeedModel ToModel(this SeedDto dto)
            => new SeedModel
            {
                Id = dto.Id,
                Name = dto.Name,
                Quantity = dto.Quantity,
                GerminationTime = dto.GerminationTime,
                Description = dto.Description,
                VegetableId = dto.VegetableId,
                ExpiryDate = dto.ExpiryDate
            };
        
        public static SeedEntity ToEntity(this SeedModel model)
            => new SeedEntity
            {
                Id = model.Id,
                Name = model.Name,
                Quantity = model.Quantity,
                GerminationTime = model.GerminationTime,
                Description = model.Description,
                VegetableId = model.VegetableId,
                ExpiryDate = model.ExpiryDate
            };
        

        public static IEnumerable<SeedModel> ToModels(this IEnumerable<SeedEntity?> entities)
        {
            return entities
                .Where(e => e != null)
                .Select(e => e!.ToModel());
        }

        public static SeedEntity ToEntity(this SeedDto dto)
            => new SeedEntity
            {
                Id = dto.Id,
                Name = dto.Name,
                Quantity = dto.Quantity,
                GerminationTime = dto.GerminationTime,
                Description = dto.Description,
                VegetableId = dto.VegetableId,
                ExpiryDate = dto.ExpiryDate
            };


        public static IEnumerable<SeedEntity> ToEntities(this IEnumerable<SeedModel> models)
            => models.Select(m => m.ToEntity());

        
        public static SeedDto ToDto(this SeedModel model)
            => new SeedDto
            {
                Id = model.Id,
                Name = model.Name,
                Quantity = model.Quantity,
                GerminationTime = model.GerminationTime,
                Description = model.Description,
                VegetableId = model.VegetableId,
                ExpiryDate = model.ExpiryDate
            };

        public static SeedDto ToDto(this SeedEntity entity)
            => new SeedDto
            {
                Id = entity.Id,
                Name = entity.Name,
                Quantity = entity.Quantity,
                GerminationTime = entity.GerminationTime,
                Description = entity.Description,
                VegetableId = entity.VegetableId,
                ExpiryDate = entity.ExpiryDate
            };

        public static IEnumerable<SeedDto> ToDtos(this IEnumerable<SeedEntity?> entities)
        {
            return entities
                .Where(e => e != null)
                .Select(e => e!.ToDto());
        }

    }
}