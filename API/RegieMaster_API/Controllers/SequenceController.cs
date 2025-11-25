using Asp.Versioning;
using DTO;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Shared;

namespace RegieMaster_API.Controllers
{
    /// <summary>
    /// Provides API endpoints for managing sequences, including retrieving, creating, updating, and deleting sequence
    /// data.
    /// </summary>
    /// <remarks>This controller handles HTTP requests related to sequences and interacts with the underlying
    /// service layer to perform CRUD operations. All endpoints require authorization with the "USER" role. The
    /// controller supports versioning and is accessible via the route "api/v{version:apiVersion}/sequences".</remarks>
    [ApiController]
    [ApiVersion("1.0")]
    [Route("api/v{version:apiVersion}/sequences")]
    public class SequenceController : ControllerBase
    {
        private readonly IGenericRespository<SequenceDTO> _service;
        private readonly ILogger<SequenceController> _logger;

        /// <summary>
        /// Initializes a new instance of the <see cref="SequenceController"/> class.
        /// </summary>
        /// <param name="service">The service used to manage and process <see cref="SequenceDTO"/> objects.</param>
        /// <param name="logger">The logger instance used to log messages for the <see cref="SequenceController"/>.</param>
        public SequenceController(IGenericRespository<SequenceDTO> service, ILogger<SequenceController> logger)
        {
            _service = service;
            _logger = logger;
        }

        /// <summary>
        /// Retrieves a paginated list of sequence based on the specified criteria.
        /// </summary>
        /// <param name="index"></param>
        /// <param name="count"></param>
        /// <param name="crtiteria"></param>
        /// <returns></returns>
        [Authorize(Roles = "USER")]
        [Route("GET/sequence")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        public async Task<IActionResult> GetAsync([FromQuery] int index = 0, [FromQuery] int count = 10, [FromQuery] string crtiteria = "ById")
        {
            _logger.LogInformation("Fetching sequences with index: {Index}, count: {Count}, criteria: {Criteria}", index, count, crtiteria);
            var result = await _service.GetAll(index, count);
            return Ok(result);
        }

        /// <summary>
        /// Creates a new sequence and returns the created sequence details.
        /// </summary>
        /// <remarks>This endpoint is restricted to users with the "USER" role. Ensure that the provided
        /// sequence data is valid and that the <see cref="SequenceDTO.Id"/> is set to 0 for new sequences.</remarks>
        /// <param name="sequence">The sequence data to be created. The <see cref="SequenceDTO.Id"/> property must be 0 for new sequences.</param>
        /// <returns>An <see cref="IActionResult"/> representing the result of the operation: <list type="bullet">
        /// <item><description><see cref="StatusCodes.Status201Created"/> if the sequence is successfully
        /// created.</description></item> <item><description><see cref="StatusCodes.Status400BadRequest"/> if the
        /// sequence data is invalid or the <see cref="SequenceDTO.Id"/> is not 0.</description></item>
        /// <item><description><see cref="StatusCodes.Status401Unauthorized"/> if the user is not authorized to perform
        /// this action.</description></item> <item><description><see cref="StatusCodes.Status500InternalServerError"/>
        /// if an unexpected error occurs.</description></item> </list></returns>
        [HttpPost]
        [Authorize(Roles = "USER")]
        [Route("POST/sequence")]
        [ProducesResponseType(StatusCodes.Status201Created)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        public async Task<IActionResult> PostAsync([FromBody] SequenceDTO sequence)
        {
            _logger.LogInformation("Inserting new sequence: {@Sequence}", sequence);
            var result = await _service.Insert(sequence);
            if (result == null)
            {
                return BadRequest("Sequence ID must be 0 for new sequences.");
            }
            return Created(nameof(PostAsync), result);
        }

        /// <summary>
        /// Updates an existing sequence with the specified identifier.
        /// </summary>
        /// <remarks>This operation requires the user to be authorized with the "USER" role. The sequence
        /// data is provided in the request body,  and the identifier of the sequence to update is specified as a query
        /// parameter.</remarks>
        /// <param name="id">The unique identifier of the sequence to update.</param>
        /// <param name="sequence">The updated sequence data to apply.</param>
        /// <returns>An <see cref="IActionResult"/> indicating the result of the operation: <list type="bullet">
        /// <item><description><see cref="StatusCodes.Status201Created"/> if the sequence was successfully
        /// updated.</description></item> <item><description><see cref="StatusCodes.Status404NotFound"/> if no sequence
        /// with the specified identifier was found.</description></item> <item><description><see
        /// cref="StatusCodes.Status401Unauthorized"/> if the user is not authorized to perform this
        /// operation.</description></item> <item><description><see cref="StatusCodes.Status500InternalServerError"/> if
        /// an unexpected error occurs.</description></item> </list></returns>
        [HttpPut]
        [Authorize(Roles = "USER")]
        [Route("PUT/sequence")]
        [ProducesResponseType(StatusCodes.Status201Created)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        public async Task<IActionResult> PutAsync([FromQuery] int id, [FromBody] SequenceDTO sequence)
        {
            _logger.LogInformation("Updating sequence with ID: {Id}, Data: {@Sequence}", id, sequence);
            var result = await _service.Update(id, sequence);
            if (result == null)
            {
                return NotFound("Sequence not found.");
            }
            return Created(nameof(PutAsync), result);
        }

        /// <summary>
        /// Deletes a sequence with the specified identifier.
        /// </summary>
        /// <remarks>This operation requires the user to be authorized with the "USER" role.</remarks>
        /// <param name="id">The unique identifier of the sequence to delete.</param>
        /// <returns>An <see cref="IActionResult"/> indicating the result of the operation: <list type="bullet">
        /// <item><description><see cref="StatusCodes.Status200OK"/> if the sequence was successfully
        /// deleted.</description></item> <item><description><see cref="StatusCodes.Status404NotFound"/> if no sequence
        /// with the specified identifier was found.</description></item> <item><description><see
        /// cref="StatusCodes.Status401Unauthorized"/> if the user is not authorized to perform this
        /// operation.</description></item> <item><description><see cref="StatusCodes.Status500InternalServerError"/> if
        /// an unexpected error occurs.</description></item> </list></returns>
        [HttpDelete]
        [Authorize(Roles = "USER")]
        [Route("DELETE/sequence")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        public async Task<IActionResult> DeleteAsync([FromQuery] int id)
        {
            _logger.LogInformation("Deleting sequence with ID: {Id}", id);
            var success = await _service.Delete(id);
            if (!success)
            {
                return NotFound("Sequence not found.");
            }
            return Ok();
        }
    }
}
