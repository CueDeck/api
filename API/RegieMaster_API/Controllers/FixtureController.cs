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
        public async Task<IActionResult> GetAsync()
        {
            var result = await _service.GetAsync();
            return Ok(result);
        }
    }
}
