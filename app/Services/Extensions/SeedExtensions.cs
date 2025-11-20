using Entities;
using Models;
using DTOs;
using Shared.Mappers;

namespace Services.Extensions
{
    public static class SeedExtensions
    {
        public static SeedModel ToModel(this SeedEntity entity){
            
            var result = Mappers.SeedMapper.GetT(entity);

            if(result != null) return result;

            var model = new SeedModel
            {
                Id = entity.Id,
                Name = entity.Name,
                Quantity = entity.Quantity,
                GerminationTime = entity.GerminationTime,
                Description = entity.Description,
                VegetableId = entity.VegetableId,
                ExpiryDate = entity.ExpiryDate
            };
            
            Mappers.SeedMapper.AddMapping(model, entity);
            return model;
            
        }
        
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
        {
            var result = Mappers.SeedMapper.GetU(model);

            if(result != null) return result;
            var entity = new SeedEntity
            {
                Id = model.Id,
                Name = model.Name,
                Quantity = model.Quantity,
                GerminationTime = model.GerminationTime,
                Description = model.Description,
                VegetableId = model.VegetableId,
                ExpiryDate = model.ExpiryDate
            };
            Mappers.SeedMapper.AddMapping(model, entity);
            return entity;
        }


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
        
        public static PagingResult<SeedModel> ToPagingModels(this PagingResult<SeedEntity> pagingEntities)
            => new PagingResult<SeedModel>
            {
                TotalCount = pagingEntities.TotalCount,
                PageIndex = pagingEntities.PageIndex,
                CountPerPage = pagingEntities.CountPerPage,
                Items = pagingEntities.Items.ToModels()
            };
        
    }
}