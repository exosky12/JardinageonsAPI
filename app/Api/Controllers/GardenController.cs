using System.Linq;
using Contracts.Interfaces;
using DTOs;
using Microsoft.AspNetCore.Mvc;

namespace Api.Controllers;

[ApiController]
[Route("api/v1/[controller]")]
[Produces("application/json")]
public class GardenController : ControllerBase
{
    private readonly IGardenRepository<GardenDto> _service;
    private readonly ILogger<GardenController> _logger;

    public GardenController(ILogger<GardenController> logger, IGardenRepository<GardenDto> service)
    {
        _logger = logger;
        _service = service;
    }

    /// <summary>
    /// Récupère tous les jardins.
    /// </summary>
    [HttpGet]
    public async Task<IActionResult> GetAll(int pageIndex = 0, int countPerPage = 10)
    {
        var gardens = await _service.GetAll(index: pageIndex, count: countPerPage);
        if (gardens == null || gardens.Items == null || !gardens.Items.Any())
        {
            _logger.LogError("Aucun jardin trouvé dans la base de données.");
            return NotFound("Aucun jardin trouvé.");
        }

        return Ok(gardens);
    }

    /// <summary>
    /// Récupère un jardin par identifiant.
    /// </summary>
    [HttpGet("{id:long}")]
    public async Task<IActionResult> GetById(long id)
    {
        var garden = await _service.GetById(id);
        if (garden == null)
        {
            _logger.LogError("Aucun jardin trouvé avec l'ID {id}.", id);
            return NotFound($"Aucun jardin trouvé avec l'ID {id}.");
        }

        return Ok(garden);
    }

    /// <summary>
    /// Crée un nouveau jardin.
    /// </summary>
    [HttpPost]
    public async Task<IActionResult> Create([FromBody] GardenDto gardenDto)
    {
        var createdGarden = await _service.Create(gardenDto);
        return CreatedAtAction(nameof(GetById), new { id = createdGarden?.Id }, createdGarden);
    }

    /// <summary>
    /// Met à jour un jardin existant.
    /// </summary>
    [HttpPut("{id:long}")]
    public async Task<IActionResult> Update(long id, [FromBody] GardenDto gardenDto)
    {
        if (id != gardenDto.Id)
        {
            _logger.LogError("L'ID dans l'URL {id} ne correspond pas à l'ID dans le corps {gardenDtoId}.", id,
                gardenDto.Id);
            return BadRequest("L'ID dans l'URL ne correspond pas à l'ID dans le corps.");
        }

        var updatedGarden = await _service.Update(id, gardenDto);
        if (updatedGarden == null)
        {
            _logger.LogError("Erreur lors de la mise à jour du jardin {gardenDto}.", gardenDto);
            return NotFound("Jardin non trouvé pour la mise à jour.");
        }

        return Ok(updatedGarden);
    }

    /// <summary>
    /// Supprime un jardin.
    /// </summary>
    [HttpDelete("{id:long}")]
    public async Task<IActionResult> Delete(long id)
    {
        var deleted = await _service.Delete(id);
        if (!deleted)
        {
            _logger.LogError("Erreur lors de la suppression du jardin avec l'id {id}.", id);
            return NotFound("Jardin non trouvé pour la suppression.");
        }

        return NoContent();
    }
}
