// using DTOs;
// using Microsoft.AspNetCore.Mvc;
// using ModelToDto.Repositories;
// namespace Api.Controllers;
//
// [ApiController]
// [Route("api/v1/[controller]")]
// [Produces("application/json")]
// public class AdviceController : ControllerBase
// {
//     private readonly AdviceDtoRepository _repository;
//     private readonly ILogger<AdviceController> _logger;
//
//     public AdviceController(ILogger<AdviceController> logger, AdviceDtoRepository repository)
//     {
//         _logger = logger;
//         _repository = repository;
//     }
//
// 	/// <summary>
// 	/// Gets all gardens.
// 	/// </summary>
// 	/// <returns>List of gardens.</returns>
// 	/// <remarks>
// 	/// ## **Sample request**:
// 	///
// 	///     GET api/v1/Advice
// 	///
// 	/// ## **Returns**
// 	///
// 	/// Returns a collection of gardens, *ie* for each element:
// 	/// - ```Id```: the unique identifier of the garden  
// 	/// - ```Name```: the name of the garden  
// 	/// - ```Description```: short description of the garden  
// 	/// - ```Price```: price of the garden  
// 	/// - ```Stock```: available quantity in stock  
// 	/// </remarks>
// 	/// <response code="200">Returns the list of gardens</response>
// 	/// <response code="404">Sent if no gardens were found</response>
// 	[HttpGet]
// 	public async Task<IActionResult> GetAll()
// 	{
// 		var gardens = await _repository.GetAll();
// 		if (gardens == null || !gardens.Any())
// 		{
// 			_logger.LogError("Aucun conseil trouvée dans la base de données.");
// 			return NotFound("Aucun conseil trouvée.");
// 		}
//
// 		return Ok(gardens);
// 	}
//
// 	[HttpGet("{id}")]
// 	public async Task<IActionResult> GetById(long id)
// 	{
// 		var garden = await _repository.GetById(id);
// 		if (garden == null)
// 		{
// 			_logger.LogError($"Aucun conseil trouvé avec l'ID {id}.");
// 			return NotFound($"Aucun conseil trouvé avec l'ID {id}.");
// 		}
//
// 		return Ok(garden);
// 	}
// }