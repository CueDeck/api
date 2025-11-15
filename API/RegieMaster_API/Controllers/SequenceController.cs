using Asp.Versioning;
using DTO;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Shared;

namespace RegieMaster_API.Controllers
{
    [ApiController]
    [ApiVersion("1.0")]
    [Route("api/v{version:apiVersion}/sequences")]
    public class SequenceController : ControllerBase
    {
        private readonly IService<SequenceDTO> _service;
        private readonly ILogger<SequenceController> _logger;

        public SequenceController(IService<SequenceDTO> service, ILogger<SequenceController> logger)
        {
            _service = service;
            _logger = logger;
        }

        [Authorize(Roles = "USER")]
        [Route("GET/sequence")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        public async Task<IActionResult> GetAsync([FromQuery] int index = 0, [FromQuery] int count = 10, [FromQuery] string crtiteria = "ById")
        {
            var result = await _service.GetAsync(index, count, crtiteria);
            return Ok(result);
        }

        [Authorize(Roles = "USER")]
        [Route("POST/sequence")]
        [ProducesResponseType(StatusCodes.Status201Created)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        public async Task<IActionResult> PostAsync([FromBody] SequenceDTO sequence)
        {
            var result = await _service.Insert(sequence);
            if (result == null)
            {
                return BadRequest("Sequence ID must be 0 for new sequences.");
            }
            return Created(nameof(PostAsync), result);
        }

        [Authorize(Roles = "USER")]
        [Route("PUT/sequence")]
        [ProducesResponseType(StatusCodes.Status201Created)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        public async Task<IActionResult> PutAsync([FromQuery] int id, [FromBody] SequenceDTO sequence)
        {
            var result = await _service.Update(id, sequence);
            if (result == null)
            {
                return NotFound("Sequence not found.");
            }
            return Created(nameof(PutAsync), result);
        }

        [Authorize(Roles = "USER")]
        [Route("DELETE/sequence")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        public async Task<IActionResult> DeleteAsync([FromQuery] int id)
        {
            var success = await _service.Delete(id);
            if (!success)
            {
                return NotFound("Sequence not found.");
            }
            return Ok();
        }
    }
}
