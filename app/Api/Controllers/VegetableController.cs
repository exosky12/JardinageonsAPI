using DTOs;
using Microsoft.AspNetCore.Mvc;
using Patterns.Repositories;

namespace Api.Controllers;

[ApiController]
[Route("api/v1/[controller]")]
[Produces("application/json")]
public class VegetableController : ControllerBase
{
    private readonly VegetableDtoRepository _repository;
    private readonly ILogger<VegetableController> _logger;

    public VegetableController(ILogger<VegetableController> logger, VegetableDtoRepository repository)
    {
        _logger = logger;
        _repository = repository;
    }

    [HttpGet]
    public async Task<IActionResult> GetAll()
    {
        var vegetables = await _repository.GetAll();
        if (vegetables == null || !vegetables.Any())
        {
            _logger.LogError("Aucun légume trouvé dans la base de données.");
            return NotFound("Aucun légume trouvé.");
        }

        return Ok(vegetables);
    }
}
