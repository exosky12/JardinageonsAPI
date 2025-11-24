using System.Linq;
using Contracts.Interfaces;
using DTOs;
using Microsoft.AspNetCore.Mvc;

namespace Api.Controllers;

[ApiController]
[Route("api/v1/[controller]")]
[Produces("application/json")]
public class VegetableController : ControllerBase
{
    private readonly IVegetableRepository<VegetableDto> _repository;
    private readonly ILogger<VegetableController> _logger;

    public VegetableController(ILogger<VegetableController> logger, IVegetableRepository<VegetableDto> repository)
    {
        _logger = logger;
        _repository = repository;
    }

    [HttpGet]
    public async Task<IActionResult> GetAll(int pageIndex = 0, int countPerPage = 10)
    {
        var vegetables = await _repository.GetAll(index: pageIndex, count: countPerPage);
        if (vegetables == null || vegetables.Items == null || !vegetables.Items.Any())
        {
            _logger.LogError("Aucun légume trouvé dans la base de données.");
            return NotFound("Aucun légume trouvé.");
        }

        return Ok(vegetables);
    }

    [HttpGet("{id:long}")]
    public async Task<IActionResult> GetById(long id)
    {
        var vegetable = await _repository.GetById(id);
        if (vegetable == null)
        {
            _logger.LogError($"Légume avec l'ID {id} non trouvé.");
            return NotFound($"Légume avec l'ID {id} non trouvé.");
        }
        return Ok(vegetable);
    }

    [HttpPost]

    public async Task<IActionResult> Create([FromBody] VegetableDto vegtable)
    {
        var createdVegetable = await _repository.Create(vegtable);
        if (createdVegetable == null)
        {
            _logger.LogError("Erreur lors de la création du légume.");
            return BadRequest("Erreur lors de la création du légume.");
        }
        return CreatedAtAction(nameof(GetById), new { id = createdVegetable.Id }, createdVegetable);
    }

    [HttpPut("{id:long}")]
    public async Task<IActionResult> Update(long id, [FromBody] VegetableDto vegetableDto)
    {
        if (id != vegetableDto.Id)
        {
            _logger.LogError("L'ID du légume ne correspond pas à l'ID dans le corps de la requête.");
            return BadRequest("L'ID du légume ne correspond pas à l'ID dans le corps de la requête.");
        }
        var updatedVegetable = await _repository.Update(vegetableDto.Id ,vegetableDto);
        if (updatedVegetable == null)
        {
            _logger.LogError($"Erreur lors de la mise à jour du légume avec l'ID {id}.");
            return BadRequest($"Erreur lors de la mise à jour du légume avec l'ID {id}.");
        }
        return Ok(updatedVegetable);
    }

    [HttpDelete("{id:long}")]
    public async Task<IActionResult> Delete(long id)
    {
        var success = await _repository.Delete(id);
        if (!success)
        {
            _logger.LogError($"Erreur lors de la suppression du légume avec l'ID {id}.");
            return NotFound($"Légume avec l'ID {id} non trouvé pour la suppression.");
        }
        return NoContent();
    }
}
