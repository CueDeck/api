using Asp.Versioning;
using DTO;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Shared;

namespace RegieMaster_API.Controllers
{
    /// <summary>
    /// Controller for all scene operations.
    /// </summary>
    [ApiController]
    [ApiVersion("1.0")]
    [Route("api/v{version:apiVersion}/scenes")]
    public class SceneController : ControllerBase
    {
        private readonly IGenericRespository<SceneDTO> _service;
        private readonly ILogger<SceneController> _logger;

        /// <summary>
        /// Initializes a new instance of the <see cref="SceneController"/> class.
        /// </summary>
        /// <param name="service">The service used to manage <see cref="SceneDTO"/> objects.</param>
        /// <param name="logger">The logger instance used to log messages for the <see cref="SceneController"/>.</param>
        public SceneController(IGenericRespository<SceneDTO> service, ILogger<SceneController> logger)
        {
            _service = service;
            _logger = logger;
        }


        /// <summary>
        /// Retrieves a collection of scenes based on the specified pagination and filtering criteria.
        /// </summary>
        /// <remarks>This method supports pagination and filtering of scenes. The user must be authorized
        /// with the "USER" role to access this endpoint.</remarks>
        /// <param name="index">The zero-based index of the first scene to retrieve. Must be non-negative. Defaults to 0.</param>
        /// <param name="count">The maximum number of scenes to retrieve. Must be greater than 0. Defaults to 10.</param>
        /// <param name="crtiteria">The criteria used to filter or sort the scenes. Defaults to "ById".</param>
        /// <returns>An <see cref="IActionResult"/> containing the requested scenes if successful, or an appropriate HTTP status
        /// code if an error occurs.</returns>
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
            var result = await _service.GetAll(index, count);
            return Ok(result);
        }

        /// <summary>
        /// Inserts a new scene into the system.
        /// </summary>
        /// <remarks>This endpoint is restricted to users with the "USER" role. Ensure that the provided
        /// scene data is valid and that the <see cref="SceneDTO.Id"/> is set to 0 for new scenes.</remarks>
        /// <param name="scene">The scene data to be inserted. The <see cref="SceneDTO.Id"/> property must be 0 for new scenes.</param>
        /// <returns>An <see cref="IActionResult"/> indicating the result of the operation: <list type="bullet"> <item>
        /// <description><see cref="StatusCodes.Status201Created"/> if the scene is successfully created.</description>
        /// </item> <item> <description><see cref="StatusCodes.Status400BadRequest"/> if the scene data is invalid or
        /// the <see cref="SceneDTO.Id"/> is not 0.</description> </item> <item> <description><see
        /// cref="StatusCodes.Status401Unauthorized"/> if the user is not authorized to perform this
        /// action.</description> </item> <item> <description><see cref="StatusCodes.Status500InternalServerError"/> if
        /// an unexpected error occurs.</description> </item> </list></returns>
        [HttpPost]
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


        /// <summary>
        /// Updates an existing scene with the specified ID using the provided data.
        /// </summary>
        /// <remarks>This operation requires the user to have the "USER" role. The scene data is provided
        /// in the request body, and the scene ID is specified as a query parameter.</remarks>
        /// <param name="id">The unique identifier of the scene to update.</param>
        /// <param name="scene">The updated scene data to apply.</param>
        /// <returns>An <see cref="IActionResult"/> indicating the result of the operation: <list type="bullet"> <item>
        /// <description><see cref="StatusCodes.Status201Created"/> if the scene was successfully updated.</description>
        /// </item> <item> <description><see cref="StatusCodes.Status404NotFound"/> if no scene with the specified ID
        /// was found.</description> </item> <item> <description><see cref="StatusCodes.Status401Unauthorized"/> if the
        /// user is not authorized to perform this operation.</description> </item> <item> <description><see
        /// cref="StatusCodes.Status500InternalServerError"/> if an unexpected error occurs.</description> </item>
        /// </list></returns>
        [HttpPut]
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


        /// <summary>
        /// Deletes the scene with the specified ID.
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        [HttpDelete]
        [Authorize(Roles = "USER")]
        [Route("DELETE/scene")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        public async Task<IActionResult> DeleteScene([FromQuery] int id)
        {
            _logger.LogInformation("Deleting scene with ID: {Id}", id);
            var result = await _service.Delete(id);
            if (!result)
            {
                return NotFound("Scene not found.");
            }
            return Ok();
        }
    }
}
