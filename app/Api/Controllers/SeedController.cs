using Contracts.Interfaces;
using DTOs;
using Microsoft.AspNetCore.Mvc;


namespace Api.Controllers;

[ApiController]
[Route("api/v1/[controller]")]
[Produces("application/json")]
public class SeedController : ControllerBase
{
    private readonly ISeedRepository<SeedDto> _repository;
    private readonly ILogger<SeedController> _logger;

    public SeedController(ILogger<SeedController> logger, ISeedRepository<SeedDto> repository)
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

    [HttpGet("{id:long}")]
    public async Task<IActionResult> GetById(long id)
    {
        var seed = await _repository.GetById(id);
        if (seed == null)
        {   
            _logger.LogError("Aucune graine avec l'id {id} trouvée dans la base de données.", id);
            return NotFound($"Graine avec l'ID {id} non trouvée.");
        }
        return Ok(seed);
    }

    [HttpPost]
    public async Task<IActionResult> Create([FromBody] SeedDto seedDto)
    {
        seedDto.ExpiryDate = seedDto.ExpiryDate.ToUniversalTime();
        var createdSeed = await _repository.Create(seedDto);
        if (createdSeed == null)
        {
            _logger.LogError("Erreur lors de la création de la graine {seedDto}.", seedDto);
            return BadRequest("Erreur lors de la création de la graine.");
        }
        return CreatedAtAction(nameof(GetById), new { id = createdSeed.Id }, createdSeed);
    }

    [HttpPut("{id:long}")]
    public async Task<IActionResult> Update(long id, [FromBody] SeedDto seedDto)
    {
        seedDto.ExpiryDate = seedDto.ExpiryDate.ToUniversalTime();
        if (id != seedDto.Id)
        {
            _logger.LogError("L'ID dans l'URL {id} ne correspond pas à l'ID dans le corps {seedDto.Id}.", id, seedDto.Id);
            return BadRequest("L'ID dans l'URL ne correspond pas à l'ID dans le corps.");
        }

        var updatedSeed = await _repository.Update(seedDto);
        if (updatedSeed == null)
        {
            _logger.LogError("Erreur lors de la mise à jour de la graine {seedDto}.", seedDto);
            return NotFound("Graine non trouvée pour la mise à jour.");
        }
        return Ok(updatedSeed);
    }

    [HttpDelete("{id:long}")]
    public async Task<IActionResult> Delete(long id)
    {
        var deleted = await _repository.Delete(id);
        if (!deleted)
        {
            _logger.LogError("Erreur lors de la suppression de la graine avec l'id {id}.", id);
            return NotFound("Graine non trouvée pour la suppression.");
        }
        return NoContent();
    }

}