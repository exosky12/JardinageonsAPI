using System.Linq;
using Contracts.Interfaces;
using DTOs;
using Microsoft.AspNetCore.Mvc;

namespace Api.Controllers;

[ApiController]
[Route("api/v1/[controller]")]
[Produces("application/json")]
public class HarvestController : ControllerBase
{
    private readonly IHarvestRepository<HarvestDto> _service;
    private readonly ILogger<HarvestController> _logger;

    public HarvestController(ILogger<HarvestController> logger, IHarvestRepository<HarvestDto> service)
    {
        _logger = logger;
        _service = service;
    }

    /// <summary>
    /// Récupère toutes les récoltes.
    /// </summary>
    [HttpGet]
    public async Task<IActionResult> GetAll(int pageIndex = 0, int countPerPage = 10)
    {
        var harvests = await _service.GetAll(index: pageIndex, count: countPerPage);
        if (harvests == null || harvests.Items == null || !harvests.Items.Any())
        {
            _logger.LogError("Aucune récolte trouvée dans la base de données.");
            return NotFound("Aucune récolte trouvée.");
        }

        return Ok(harvests);
    }

    /// <summary>
    /// Récupère une récolte par identifiant.
    /// </summary>
    [HttpGet("{id:long}")]
    public async Task<IActionResult> GetById(long id)
    {
        var harvest = await _service.GetById(id);
        if (harvest == null)
        {
            _logger.LogError("Aucune récolte trouvée avec l'ID {id}.", id);
            return NotFound($"Aucune récolte trouvée avec l'ID {id}.");
        }

        return Ok(harvest);
    }

    /// <summary>
    /// Crée une nouvelle récolte.
    /// </summary>
    [HttpPost]
    public async Task<IActionResult> Create([FromBody] HarvestDto harvestDto)
    {
        var createdHarvest = await _service.Create(harvestDto);
        return CreatedAtAction(nameof(GetById), new { id = createdHarvest?.Id }, createdHarvest);
    }

    /// <summary>
    /// Met à jour une récolte existante.
    /// </summary>
    [HttpPut("{id:long}")]
    public async Task<IActionResult> Update(long id, [FromBody] HarvestDto harvestDto)
    {
        if (id != harvestDto.Id)
        {
            _logger.LogError("L'ID dans l'URL {id} ne correspond pas à l'ID dans le corps {harvestDtoId}.", id,
                harvestDto.Id);
            return BadRequest("L'ID dans l'URL ne correspond pas à l'ID dans le corps.");
        }

        var updatedHarvest = await _service.Update(id, harvestDto);
        if (updatedHarvest == null)
        {
            _logger.LogError("Erreur lors de la mise à jour de la récolte {harvestDto}.", harvestDto);
            return NotFound("Récolte non trouvée pour la mise à jour.");
        }

        return Ok(updatedHarvest);
    }

    /// <summary>
    /// Supprime une récolte.
    /// </summary>
    [HttpDelete("{id:long}")]
    public async Task<IActionResult> Delete(long id)
    {
        var deleted = await _service.Delete(id);
        if (!deleted)
        {
            _logger.LogError("Erreur lors de la suppression de la récolte avec l'id {id}.", id);
            return NotFound("Récolte non trouvée pour la suppression.");
        }

        return NoContent();
    }
}
