using Entities;
using Models;
using DTOs;

namespace Services.Extensions
{
    public static class AdviceExtensions
    {
        public static AdviceModel ToModel(this AdviceEntity entity)
            => new AdviceModel
			{
				Id = entity.Id,
				Month = entity.Month,
				Titre = entity.Titre,
				Advice = entity.Advice
			};

        public static IEnumerable<AdviceModel> ToModels(this IEnumerable<AdviceEntity> entities)
            => entities.Select(e => e.ToModel());

        public static AdviceEntity ToEntity(this AdviceModel model)
            => new AdviceEntity
            {
                 Id = model.Id,
				Month = model.Month,
				Titre = model.Titre,
				Advice = model.Advice
            };

        public static IEnumerable<AdviceEntity> ToEntities(this IEnumerable<AdviceModel> models)
            => models.Select(m => m.ToEntity());


        public static AdviceDto ToDto(this AdviceModel model)
            => new AdviceDto
            {
                Id = model.Id,
				Month = model.Month,
				Titre = model.Titre,
				Advice = model.Advice
            };
        
        public static AdviceDto ToDto(this AdviceEntity entity)
            => new AdviceDto()
            {
                Id = entity.Id,
                Month = entity.Month,
                Titre = entity.Titre,
                Advice = entity.Advice
            };
        public static AdviceEntity ToEntity(this AdviceDto dto)
            => new AdviceEntity()
            {
                Id = dto.Id,
                Month = dto.Month,
                Titre = dto.Titre,
                Advice = dto.Advice
            };

        public static IEnumerable<AdviceDto> ToDTOs(this IEnumerable<AdviceModel> models)
            => models.Select(m => m.ToDto());
    }
}