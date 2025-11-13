using Entities;
using Models;
using DTOs;

namespace Services.Extensions
{
    public static class GardenExtensions
    {
        public static GardenModel ToModel(this GardenEntity entity)
            => new GardenModel
            {
                Id = entity.Id,
                Name = entity.Name,
                Canvas_JSON = entity.Canvas_JSON
            };

        public static IEnumerable<GardenModel> ToModels(this IEnumerable<GardenEntity> entities)
            => entities.Select(e => e.ToModel());

        public static GardenEntity ToEntity(this GardenModel model)
            => new GardenEntity
            {
                Id = model.Id,
                Name = model.Name,
                Canvas_JSON = model.Canvas_JSON
            };

        public static IEnumerable<GardenEntity> ToEntities(this IEnumerable<GardenModel> models)
            => models.Select(m => m.ToEntity());


        public static GardenDto ToDTO(this GardenModel model)
            => new GardenDto
            {
                Id = model.Id,
                Name = model.Name,
                Canvas_JSON = model.Canvas_JSON
            };
        
        public static GardenEntity ToEntity(this GardenDto dto)
            => new GardenEntity()
            {
                Id = dto.Id,
                Name = dto.Name,
                Canvas_JSON = dto.Canvas_JSON
            };
        
        public static GardenDto ToDto(this GardenEntity entity)
            => new GardenDto()
            {
                Id = entity.Id,
                Name = entity.Name,
                Canvas_JSON = entity.Canvas_JSON
            };

        public static IEnumerable<GardenDto> ToDTOs(this IEnumerable<GardenModel> models)
            => models.Select(m => m.ToDTO());
    }
}