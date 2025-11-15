using Asp.Versioning;
using DTO;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Shared;

namespace RegieMaster_API.Controllers
{
    [ApiController]
    [ApiVersion("1.0")]
    [Route("api/v{version:apiVersion}/fixtures")]
    public class SceneController : ControllerBase
    {
        private readonly IService<SceneDTO> _service;
        private readonly ILogger<SceneController> _logger;

        public SceneController(IService<SceneDTO> service, ILogger<SceneController> logger)
        {
            _service = service;
            _logger = logger;
        }

        [Authorize(Roles = "USER")]
        [Route("GET/scene")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        public async Task<IActionResult> GetScene([FromQuery] int index = 0, [FromQuery] int count = 10, [FromQuery] string crtiteria = "ById")
        {
            _logger.LogInformation("Fetching scenes with index: {Index}, count: {Count}, criteria: {Criteria}", index, count, crtiteria);
            var result = await _service.GetAsync(index, count, crtiteria);
            return Ok(result);
        }

        [Authorize(Roles = "USER")]
        [Route("POST/scene")]
        [ProducesResponseType(StatusCodes.Status201Created)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        public async Task<IActionResult> PostScene([FromBody] SceneDTO scene)
        {
            _logger.LogInformation("Inserting new scene: {@Scene}", scene);
            var result = await _service.Insert(scene);
            if (result == null)
            {
                return BadRequest("Scene ID must be 0 for new scenes.");
            }
            return Created(nameof(PostScene), result);
        }

        [Authorize(Roles = "USER")]
        [Route("PUT/scene")]
        [ProducesResponseType(StatusCodes.Status201Created)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        public async Task<IActionResult> PutScene([FromQuery] int id, [FromBody] SceneDTO scene)
        {
            _logger.LogInformation("Updating scene with ID: {Id}, New Data: {@Scene}", id, scene);
            var result = await _service.Update(id, scene);
            if (result == null)
            {
                return NotFound("Scene not found.");
            }
            return Created(nameof(PutScene), result);
        }

        [Authorize(Roles = "USER")]
        [Route("DELETE/scene")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        public async Task<IActionResult> DeleteScene([FromQuery] int id)
        {
            var result = await _service.Delete(id);
            if (!result)
            {
                return NotFound("Scene not found.");
            }
            return Ok();
        }
    }
}
