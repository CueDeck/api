using Asp.Versioning;
using DTO;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Newtonsoft.Json;
using Shared;
using System.Net;
using StubbedDtoLib;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Authorization;

namespace RegieMaster_API.Controllers
{
    [ApiController]
    [ApiVersion("1.0")]
    [Route("api/v{version:apiVersion}/fixtures")]
    public class FixtureController : ControllerBase
    {
        private readonly IService<FixtureDTO> _service;
        private readonly ILogger<FixtureController> _logger;

        public FixtureController(IService<FixtureDTO> service, ILogger<FixtureController> logger)
        {
            _service = service;
            _logger = logger;
        }

        [Authorize(Roles = "USER")]
        [Route("GET/fixture")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        public async Task<IActionResult> GetFixtures([FromQuery] int index = 0, [FromQuery] int count = 10, [FromQuery] string crtiteria = "ById")
        {
            _logger.LogInformation("Fetching fixtures with index: {Index}, count: {Count}, criteria: {Criteria}", index, count, crtiteria);
            var result = await _service.GetAsync(index, count, crtiteria);
            return Ok(result);
        }

        [Authorize(Roles = "USER")]
        [Route("POST/fixture")]
        [ProducesResponseType(StatusCodes.Status201Created)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        public async Task<IActionResult> PostFixture([FromBody] FixtureDTO fixture)
        {
            _logger.LogInformation("Inserting new fixture: {@Fixture}", fixture);
            var result = await _service.Insert(fixture);
            if (result == null)
            {
                return BadRequest("Fixture ID must be 0 for new fixtures.");
            }
            return Created(nameof(PostFixture), result);
        }

        [Authorize(Roles = "USER")]
        [Route("PUT/fixture")]
        [ProducesResponseType(StatusCodes.Status201Created)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        public async Task<IActionResult> PutFixture([FromQuery] int id, [FromBody] FixtureDTO fixture)
        {
            _logger.LogInformation("Updating fixture with ID: {Id}, New Data: {@Fixture}", id, fixture);
            var result = await _service.Update(id, fixture);
            if (result == null)
            {
                return NotFound("Fixture not found.");
            }
            return Created(nameof(PutFixture), result);
        }

        [Authorize(Roles = "USER")]
        [Route("DELETE/fixture")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        public async Task<IActionResult> DeleteFixture([FromQuery] int id)
        {
            _logger.LogInformation("Deleting fixture with ID: {Id}", id);
            bool success = await _service.Delete(id);
            if (!success)
            {
                return NotFound("Fixture not found.");
            }
            return Ok();

        }
    }
}
