using DTOs;
using Microsoft.AspNetCore.Mvc;
using ModelToDto.Repositories;

namespace Api.Controllers;

[ApiController]
[Route("api/v1/[controller]")]
[Produces("application/json")]
public class SeedController : ControllerBase
{
    private readonly SeedDtoRepository _repository;
    private readonly ILogger<SeedController> _logger;

    public SeedController(ILogger<SeedController> logger, SeedDtoRepository repository)
    {
        _logger = logger;
        _repository = repository;
    }

    /// <summary>
    /// Gets all seeds.
    /// </summary>
    /// <returns>List of seeds.</returns>
    /// <remarks>
    /// ## **Sample request**:
    ///
    ///     GET api/v1/Seed
    ///
    /// ## **Returns**
    ///
    /// Returns a collection of seeds, *ie* for each element:
    /// - ```Id```: the unique identifier of the seed  
    /// - ```Name```: the name of the seed  
    /// - ```Description```: short description of the seed  
    /// - ```Price```: price of the seed  
    /// - ```Stock```: available quantity in stock  
    /// </remarks>
    /// <response code="200">Returns the list of seeds</response>
    /// <response code="404">Sent if no seeds were found</response>
    [HttpGet]
    public async Task<IActionResult> GetAll()
    {
        var seeds = await _repository.GetAll();
        if (seeds == null || !seeds.Any())
        {
            _logger.LogError("Aucune graine trouvée dans la base de données.");
            return NotFound("Aucune graine trouvée.");
        }

        return Ok(seeds);
    }
}