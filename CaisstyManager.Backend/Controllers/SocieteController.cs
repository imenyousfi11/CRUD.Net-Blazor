using Microsoft.AspNetCore.Mvc;
using CaisstyManager.Backend.DTO;
using CaisstyManager.Backend.Responses;
using CaisstyManager.Backend.Services;

namespace CaisstyManager.Backend.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [Produces("application/json")]
    public class SocieteController : ControllerBase
    {
        private readonly ISocieteService _service;
        private readonly ILogger<SocieteController> _logger;

        public SocieteController(ISocieteService service, ILogger<SocieteController> logger)
        {
            _service = service;
            _logger = logger;
        }

        [HttpGet]
        public async Task<ActionResult<ApiResponse<IEnumerable<SocieteDTO>>>> GetAll()
        {
            _logger.LogInformation("Récupération de toutes les sociétés");
            var result = await _service.GetAllAsync();
            return Ok(result);
        }

        [HttpGet("active")]
        public async Task<ActionResult<ApiResponse<IEnumerable<SocieteDTO>>>> GetActive()
        {
            _logger.LogInformation("Récupération des sociétés actives");
            var result = await _service.GetActiveAsync();
            return Ok(result);
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<ApiResponse<SocieteDTO>>> GetById(int id)
        {
            _logger.LogInformation("Récupération de la société avec ID: {Id}", id);
            var result = await _service.GetByIdAsync(id);

            if (!result.Success)
                return NotFound(result);

            return Ok(result);
        }

        [HttpPost]
        public async Task<ActionResult<ApiResponse<SocieteDTO>>> Create([FromBody] CreateSocieteDTO createDto)
        {
            if (!ModelState.IsValid)
                return BadRequest(ApiResponse<SocieteDTO>.Error("Données invalides"));

            _logger.LogInformation("Création d'une nouvelle société: {Nom}", createDto.Nom);
            var result = await _service.CreateAsync(createDto);

            if (!result.Success)
                return BadRequest(result);

            return CreatedAtAction(nameof(GetById), new { id = result.Data?.Id }, result);
        }

        [HttpPut("{id}")]
        public async Task<ActionResult<ApiResponse<SocieteDTO>>> Update(int id, [FromBody] UpdateSocieteDTO updateDto)
        {
            if (id != updateDto.Id)
                return BadRequest(ApiResponse<SocieteDTO>.Error("L'ID ne correspond pas"));

            if (!ModelState.IsValid)
                return BadRequest(ApiResponse<SocieteDTO>.Error("Données invalides"));

            _logger.LogInformation("Mise à jour de la société avec ID: {Id}", id);
            var result = await _service.UpdateAsync(updateDto);

            if (!result.Success)
                return BadRequest(result);

            return Ok(result);
        }

        [HttpDelete("{id}")]
        public async Task<ActionResult<ApiResponse<bool>>> Delete(int id)
        {
            _logger.LogInformation("Suppression de la société avec ID: {Id}", id);
            var result = await _service.DeleteAsync(id);

            if (!result.Success)
                return NotFound(result);

            return Ok(result);
        }
    }
}