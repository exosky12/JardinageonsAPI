using Entities;
using Models;
using DTOs;
using Shared.Utils;

namespace Services.Extensions
{
    public static class SeedExtensions
    {
        public static SeedModel ToModel(this SeedEntity entity){
            
            var result = Mappers.SeedGenericMapper.GetT(entity);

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
            
            Mappers.SeedGenericMapper.AddMapping(model, entity);
            return model;
            
        }
        
        public static SeedEntity ToEntity(this SeedModel model)
        {
            var existing = Mappers.SeedGenericMapper.GetU(model);
            if (existing != null) return existing;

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

            Mappers.SeedGenericMapper.AddMapping(model, entity);
            

            return entity;
        }
        
        public static void AddRange<T>(this HashSet<T> set, IEnumerable<T> ts)
        {
            foreach(var t in ts)
            {
                set.Add(t);
            }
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
        
        public static PagingResult<SeedDto> ToPagingDtos(this PagingResult<SeedModel> pagingModels)
            => new PagingResult<SeedDto>
            {
                TotalCount   = pagingModels.TotalCount,
                PageIndex    = pagingModels.PageIndex,
                CountPerPage = pagingModels.CountPerPage,
                Items        = pagingModels.Items.Select(m => m.ToDto()).ToList()
            };


        
        
    }
}