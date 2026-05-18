using Microsoft.AspNetCore.Mvc;
using CaisstyManager.Backend.DTO;
using CaisstyManager.Backend.Responses;
using CaisstyManager.Backend.Services;

namespace CaisstyManager.Backend.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [Produces("application/json")]
    public class EtablissementController : ControllerBase
    {
        private readonly IEtablissementService _service;
        private readonly ILogger<EtablissementController> _logger;

        public EtablissementController(IEtablissementService service, ILogger<EtablissementController> logger)
        {
            _service = service;
            _logger = logger;
        }

        /// <summary>
        /// Récupère tous les établissements
        /// </summary>
        [HttpGet]
        public async Task<ActionResult<ApiResponse<IEnumerable<EtablissementDTO>>>> GetAll()
        {
            _logger.LogInformation("Récupération de tous les établissements");
            var result = await _service.GetAllAsync();
            return Ok(result);
        }

        /// <summary>
        /// Récupère uniquement les établissements actifs
        /// </summary>
        [HttpGet("active")]
        public async Task<ActionResult<ApiResponse<IEnumerable<EtablissementDTO>>>> GetActive()
        {
            _logger.LogInformation("Récupération des établissements actifs");
            var result = await _service.GetActiveAsync();
            return Ok(result);
        }

        /// <summary>
        /// Récupère un établissement par son ID
        /// </summary>
        [HttpGet("{id}")]
        public async Task<ActionResult<ApiResponse<EtablissementDTO>>> GetById(int id)
        {
            _logger.LogInformation("Récupération de l'établissement avec ID: {Id}", id);
            var result = await _service.GetByIdAsync(id);
            
            if (!result.Success)
                return NotFound(result);
                
            return Ok(result);
        }

        /// <summary>
        /// Crée un nouvel établissement
        /// </summary>
        [HttpPost]
        public async Task<ActionResult<ApiResponse<EtablissementDTO>>> Create([FromBody] CreateEtablissementDTO createDto)
        {
            if (!ModelState.IsValid)
                return BadRequest(ApiResponse<EtablissementDTO>.Error("Données invalides"));

            _logger.LogInformation("Création d'un nouvel établissement: {Nom}", createDto.Nom);
            var result = await _service.CreateAsync(createDto);
            
            if (!result.Success)
                return BadRequest(result);
                
            return CreatedAtAction(nameof(GetById), new { id = result.Data?.Id }, result);
        }

        /// <summary>
        /// Met à jour un établissement existant
        /// </summary>
        [HttpPut("{id}")]
        public async Task<ActionResult<ApiResponse<EtablissementDTO>>> Update(int id, [FromBody] UpdateEtablissementDTO updateDto)
        {
            if (id != updateDto.Id)
                return BadRequest(ApiResponse<EtablissementDTO>.Error("L'ID ne correspond pas"));

            if (!ModelState.IsValid)
                return BadRequest(ApiResponse<EtablissementDTO>.Error("Données invalides"));

            _logger.LogInformation("Mise à jour de l'établissement avec ID: {Id}", id);
            var result = await _service.UpdateAsync(updateDto);
            
            if (!result.Success)
                return BadRequest(result);
                
            return Ok(result);
        }

        /// <summary>
        /// Supprime (désactive) un établissement
        /// </summary>
        [HttpDelete("{id}")]
        public async Task<ActionResult<ApiResponse<bool>>> Delete(int id)
        {
            _logger.LogInformation("Suppression de l'établissement avec ID: {Id}", id);
            var result = await _service.DeleteAsync(id);
            
            if (!result.Success)
                return NotFound(result);
                
            return Ok(result);
        }
    }
}