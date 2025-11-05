using DTOs;
using Microsoft.AspNetCore.Mvc;
using Patterns.Interfaces;
using Patterns.Repositories;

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
