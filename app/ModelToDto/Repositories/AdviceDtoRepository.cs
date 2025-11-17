// namespace ModelToDto.Repositories;
// using Contracts.Interfaces;
// using DTOs;
// using ModelToEntity.Managers;
// using Shared.Enums;
// using Services.Extensions;
//
//
// public class AdviceDtoRepository: IAdviceRepository<AdviceDto>
// {
//     
//     private AdviceManager _dbManager { get; set; }
//
//     public AdviceDtoRepository(AdviceManager dbManager)
//     {
//         _dbManager = dbManager;
//     }
//
//     public async Task<AdviceDto?> GetById(long id)
//     {
//         var test = await _dbManager.GetById(id);
//         return test == null ? null : new AdviceDto
// 		{
// 			Id = test.Id,
// 			Month = test.Month,
// 			Titre = test.Titre,
// 			Advice = test.Advice
//
// 		};
//     }
//
//     public Task<IEnumerable<AdviceDto>> GetAll(OrderingCriteria criterium = OrderingCriteria.None, int index = 0,
//         int count = 10)
//     {
//         var advices =  _dbManager.GetAll(criterium, index, count);
//         return Task.FromResult(advices.Result.Select(advice => new AdviceDto
// 		{
// 			Id = advice.Id,
// 			Month = advice.Month,
// 			Titre = advice.Titre,
// 			Advice = advice.Advice
//
//
// 		}));
//                 
//     }
//
//     public async Task<AdviceDto?> Create(AdviceDto dto)
//     {
// 	    var result = await _dbManager.Create(dto.ToEntity());
// 	    return result?.ToDto();
//     }
//
//     public async Task<AdviceDto?> Update(AdviceDto dto)
//     {
// 	    var result = await _dbManager.Update(dto.ToEntity());
// 	    return result?.ToDto();
//     }
//
//     public async Task<bool> Delete(long id)
//     {
// 	    var result = await _dbManager.Delete(id);
// 	    return result;
//     }
// }