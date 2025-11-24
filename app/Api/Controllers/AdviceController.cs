using System.Linq;
using Contracts.Interfaces;
using DTOs;
using Microsoft.AspNetCore.Mvc;

namespace Api.Controllers;

[ApiController]
[Route("api/v1/[controller]")]
[Produces("application/json")]
public class AdviceController : ControllerBase
{
    private readonly IAdviceRepository<AdviceDto> _service;
    private readonly ILogger<AdviceController> _logger;

    public AdviceController(ILogger<AdviceController> logger, IAdviceRepository<AdviceDto> service)
    {
        _logger = logger;
        _service = service;
    }

    /// <summary>
    /// Récupère tous les conseils.
    /// </summary>
    [HttpGet]
    public async Task<IActionResult> GetAll(int pageIndex = 0, int countPerPage = 10)
    {
        var advices = await _service.GetAll(index: pageIndex, count: countPerPage);
        if (advices == null || advices.Items == null || !advices.Items.Any())
        {
            _logger.LogError("Aucun conseil trouvé dans la base de données.");
            return NotFound("Aucun conseil trouvé.");
        }

        return Ok(advices);
    }

    /// <summary>
    /// Récupère un conseil par identifiant.
    /// </summary>
    [HttpGet("{id:long}")]
    public async Task<IActionResult> GetById(long id)
    {
        var advice = await _service.GetById(id);
        if (advice == null)
        {
            _logger.LogError("Aucun conseil trouvé avec l'ID {id}.", id);
            return NotFound($"Aucun conseil trouvé avec l'ID {id}.");
        }

        return Ok(advice);
    }

    /// <summary>
    /// Crée un nouveau conseil.
    /// </summary>
    [HttpPost]
    public async Task<IActionResult> Create([FromBody] AdviceDto adviceDto)
    {
        var createdAdvice = await _service.Create(adviceDto);
        return CreatedAtAction(nameof(GetById), new { id = createdAdvice?.Id }, createdAdvice);
    }

    /// <summary>
    /// Met à jour un conseil existant.
    /// </summary>
    [HttpPut("{id:long}")]
    public async Task<IActionResult> Update(long id, [FromBody] AdviceDto adviceDto)
    {
        if (id != adviceDto.Id)
        {
            _logger.LogError("L'ID dans l'URL {id} ne correspond pas à l'ID dans le corps {adviceDtoId}.", id,
                adviceDto.Id);
            return BadRequest("L'ID dans l'URL ne correspond pas à l'ID dans le corps.");
        }

        var updatedAdvice = await _service.Update(id, adviceDto);
        if (updatedAdvice == null)
        {
            _logger.LogError("Erreur lors de la mise à jour du conseil {adviceDto}.", adviceDto);
            return NotFound("Conseil non trouvé pour la mise à jour.");
        }

        return Ok(updatedAdvice);
    }

    /// <summary>
    /// Supprime un conseil.
    /// </summary>
    [HttpDelete("{id:long}")]
    public async Task<IActionResult> Delete(long id)
    {
        var deleted = await _service.Delete(id);
        if (!deleted)
        {
            _logger.LogError("Erreur lors de la suppression du conseil avec l'id {id}.", id);
            return NotFound("Conseil non trouvé pour la suppression.");
        }

        return NoContent();
    }
}
