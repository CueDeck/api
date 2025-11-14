using Asp.Versioning;
using DTO;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Newtonsoft.Json;
using Shared;
using System.Net;
using StubbedDtoLib;
using System.Threading.Tasks;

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

        [Route("GET/fixture")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        public async Task<IActionResult> GetFixtures([FromQuery] int index = 0, [FromQuery] int count = 10, [FromQuery] string crtiteria = "ById")
        {
            var result = await _service.GetAsync(index, count, crtiteria);
            return Ok(result);
        }

        [Route("POST/fixture")]
        [ProducesResponseType(StatusCodes.Status201Created)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        public async Task<IActionResult> PostFixture([FromBody] FixtureDTO fixture)
        {
            var result = await _service.Insert(fixture);
            if (result == null)
            {
                return BadRequest("Fixture ID must be 0 for new fixtures.");
            }
            return Created(nameof(PostFixture), result);
        }

        [Route("PUT/fixture")]
        [ProducesResponseType(StatusCodes.Status201Created)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<IActionResult> PutFixture([FromQuery] int id, [FromBody] FixtureDTO fixture)
        {
            var result = await _service.Update(id, fixture);
            if (result == null)
            {
                return NotFound("Fixture not found.");
            }
            return Created(nameof(PutFixture), result);
        }

        [Route("DELETE/fixture")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<IActionResult> DeleteFixture([FromQuery] int id)
        {
            bool success = await _service.Delete(id);
            if (!success)
            {
                return NotFound("Fixture not found.");
            }
            return Ok();

        }
    }
}
