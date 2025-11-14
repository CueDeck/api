using Asp.Versioning;
using DTO;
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
        /*
        [Route("GET/scene")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        public async Task<IActionResult> GetAsync()
        {
            var result = await _service.GetAsync();
            return Ok(result);
        }*/
    }
}
