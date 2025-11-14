using Asp.Versioning;
using DTO;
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
        /*
        [Route("GET/sequence")]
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
