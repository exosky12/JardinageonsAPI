using Contracts.Interfaces;
using DTOs;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace Api.Controllers;

[ApiController]
[Route("api/v1/[controller]")]
[Produces("application/json")]
public class SeedController : ControllerBase
{
    private readonly ISeedRepository<SeedDto, SeedDto> _service;

    // private readonly IVegetableservice<VegetableDto> _vegeRepo;
    private readonly ILogger<SeedController> _logger;

    // IVegetableservice<VegetableDto> vegeRepo
    public SeedController(ILogger<SeedController> logger, ISeedRepository<SeedDto, SeedDto> service)
    {
        _logger = logger;
        _service = service;
        // _vegeRepo = vegeRepo;
    }

    /// <summary>
    /// Récupère toutes les graines disponibles.
    /// </summary>
    /// <returns>Liste de toutes les graines existantes.</returns>
    /// <remarks>
    /// ## **Exemple de requête**
    ///
    ///     GET api/v1/Seed
    ///
    /// ## **Retourne**
    ///
    /// Une collection de graines, chaque élément contenant :
    /// - `Id` : identifiant unique  
    /// - `Name` : nom de la graine  
    /// - `Description` : description courte  
    /// - `Price` : prix de la graine  
    /// - `Stock` : quantité disponible  
    /// </remarks>
    /// <response code="200">Retourne la liste complète des graines</response>
    /// <response code="404">Aucune graine trouvée</response>
    [HttpGet]
    public async Task<IActionResult> GetAll(int pageIndex = 0, int countPerPage = 10)
    {
        var seedsPaged = await _service.GetAll(index: pageIndex, count: countPerPage);

        if (seedsPaged == null || seedsPaged.Items == null || !seedsPaged.Items.Any())
        {
            _logger.LogError("Aucune graine trouvée dans la base de données.");
            return NotFound("Aucune graine trouvée.");
        }

        return Ok(seedsPaged);
    }


    /// <summary>
    /// Récupère une graine par son identifiant.
    /// </summary>
    /// <param name="id">Identifiant unique de la graine.</param>
    /// <returns>La graine correspondante si trouvée.</returns>
    /// <remarks>
    /// ## **Exemple de requête**
    ///
    ///     GET api/v1/Seed/3
    ///
    /// ## **Retourne**
    ///
    /// Un objet `SeedDto` contenant :
    /// - `Id`  
    /// - `Name`  
    /// - `Description`  
    /// - `Price`  
    /// - `Stock`  
    /// - `ExpiryDate`  
    /// </remarks>
    /// <response code="200">Retourne la graine demandée</response>
    /// <response code="404">Aucune graine trouvée avec cet identifiant</response>
    [HttpGet("{id:long}")]
    public async Task<IActionResult> GetById(long id)
    {
        var seed = await _service.GetById(id);
        if (seed == null)
        {
            _logger.LogError("Aucune graine avec l'id {id} trouvée dans la base de données.", id);
            return NotFound($"Graine avec l'ID {id} non trouvée.");
        }

        return Ok(seed);
    }

    /// <summary>
    /// Crée une nouvelle graine.
    /// </summary>
    /// <param name="seedDto">Objet représentant la graine à créer.</param>
    /// <returns>La graine nouvellement créée.</returns>
    /// <remarks>
    /// ## **Exemple de requête**
    ///
    ///     POST api/v1/Seed
    ///     {
    ///         "name": "Tomate cerise",
    ///         "description": "Petite graine de tomate sucrée",
    ///         "price": 3.5,
    ///         "stock": 120,
    ///         "expiryDate": "2026-03-10T00:00:00Z"
    ///     }
    ///
    /// ## **Retourne**
    ///
    /// L’objet complet avec son `Id` généré.
    /// </remarks>
    /// <response code="201">Retourne la graine créée</response>
    /// <response code="400">Erreur lors de la création de la graine</response>
    [HttpPost]
    public async Task<IActionResult> Create([FromBody] SeedDto seedDto)
    {
        seedDto.ExpiryDate = seedDto.ExpiryDate;
        // var vegetable = await _vegeRepo.GetById(seedDto.VegetableId ?? 0);
        // if (seedDto.VegetableId != null && vegetable == null)
        // {
        //     return BadRequest("Le légume spécifié n'existe pas.");
        // }
        var createdSeed = await _service.Create(seedDto);
        // if (createdSeed == null)
        // {
        //     _logger.LogError("Erreur lors de la création de la graine {seedDto}.", seedDto);
        //     return BadRequest("Erreur lors de la création de la graine.");
        // }
        return CreatedAtAction(nameof(GetById), new { id = createdSeed?.Id }, createdSeed);
    }

    /// <summary>
    /// Met à jour une graine existante.
    /// </summary>
    /// <param name="id">Identifiant unique de la graine à modifier.</param>
    /// <param name="seedDto">Nouvelles informations de la graine.</param>
    /// <returns>La graine mise à jour.</returns>
    /// <remarks>
    /// ## **Exemple de requête**
    ///
    ///     PUT api/v1/Seed/5
    ///     {
    ///         "id": 5,
    ///         "name": "Courgette verte",
    ///         "description": "Variété longue et douce",
    ///         "price": 2.9,
    ///         "stock": 80,
    ///         "expiryDate": "2026-06-01T00:00:00Z"
    ///     }
    /// </remarks>
    /// <response code="200">Retourne la graine mise à jour</response>
    /// <response code="400">L’ID dans l’URL ne correspond pas à celui du corps</response>
    /// <response code="404">Aucune graine trouvée pour la mise à jour</response>
    [HttpPut("{id:long}")]
    public async Task<IActionResult> Update(long id, [FromBody] SeedDto seedDto)
    {
        seedDto.ExpiryDate = seedDto.ExpiryDate;
        // var vegetable = await _vegeRepo.GetById(seedDto.VegetableId ?? 0);
        // if (seedDto.VegetableId != null && vegetable == null)
        // {
        //     return BadRequest("Le légume spécifié n'existe pas.");
        // }

        if (id != seedDto.Id)
        {
            _logger.LogError("L'ID dans l'URL {id} ne correspond pas à l'ID dans le corps {seedDto.Id}.", id,
                seedDto.Id);
            return BadRequest("L'ID dans l'URL ne correspond pas à l'ID dans le corps.");
        }

        var updatedSeed = await _service.Update(id, seedDto);
        if (updatedSeed == null)
        {
            _logger.LogError("Erreur lors de la mise à jour de la graine {seedDto}.", seedDto);
            return NotFound("Graine non trouvée pour la mise à jour.");
        }

        return Ok(updatedSeed);
    }

    /// <summary>
    /// Supprime une graine existante.
    /// </summary>
    /// <param name="id">Identifiant unique de la graine à supprimer.</param>
    /// <returns>Aucune donnée (204 No Content).</returns>
    /// <remarks>
    /// ## **Exemple de requête**
    ///
    ///     DELETE api/v1/Seed/8
    /// </remarks>
    /// <response code="204">Suppression réussie</response>
    /// <response code="404">Aucune graine trouvée pour la suppression</response>
    [HttpDelete("{id:long}")]
    public async Task<IActionResult> Delete(long id)
    {
        var deleted = await _service.Delete(id);
        if (!deleted)
        {
            _logger.LogError("Erreur lors de la suppression de la graine avec l'id {id}.", id);
            return NotFound("Graine non trouvée pour la suppression.");
        }

        return NoContent();
    }
}
