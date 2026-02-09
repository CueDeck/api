using Asp.Versioning;
using DTO;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;
using RegieMaster.Services.Interfaces;

namespace RegieMaster_API.Controllers
{
    /// <summary>
    /// API controller for managing sequences, providing endpoints for retrieval, creation, update, deletion, and scene
    /// management within sequences.
    /// </summary>
    /// <param name="service">The service used to manage <see cref="SequenceDto"/> objects. This service provides the core business logic
    /// for sequence-related operations.</param>
    /// <param name="logger">The logger instance used to log diagnostic and operational information for the controller.</param>
    [ApiController]
    [ApiVersion("2.0")]
    [Route("api/v{version:apiVersion}/sequence")]
    [Authorize(Roles = "USER")]
    public class SequenceController(ISequenceService service, ILogger<SequenceController> logger) : ControllerBase
    {
        private readonly ISequenceService _service = service;
        private readonly ILogger<SequenceController> _logger = logger;

        /// <summary>
        /// Retrieves a paginated list of sequences based on the specified criteria.
        /// </summary>
        /// <remarks>This endpoint requires the user to be authorized with the "USER" role. The method
        /// supports pagination and filtering to efficiently retrieve sequences. Ensure that the <paramref name="index"/>
        /// and <paramref name="count"/> parameters are within valid ranges to avoid errors.
        /// </remarks>
        /// <param name="id">Identifier of the spectacle</param>
        /// <param name="index">The zero-based index of the first sequence to retrieve. Must be non-negative.</param>
        /// <param name="count">The maximum number of sequences to retrieve. Must be greater than zero.</param>
        /// <param name="crtiteria">The criteria used to filter or sort the sequences. Defaults to "ById".</param>
        /// <returns>An <see cref="IActionResult"/> containing the list of fixtures if the operation is successful. Possible HTTP
        /// status codes include: <list type="bullet"> <item><description>200 OK: The sequences were successfully
        /// retrieved.</description></item> <item><description>400 Bad Request: The request parameters are
        /// invalid.</description></item> <item><description>401 Unauthorized: The user is not authorized to access this
        /// endpoint.</description></item> <item><description>404 Not Found: No sequences were found matching the
        /// specified criteria.</description></item> <item><description>500 Internal Server Error: An unexpected error
        /// occurred on the server.</description></item> </list></returns>
        [HttpGet]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        public async Task<IActionResult> GetSequence([FromQuery] long id, [FromQuery] int index = 0, [FromQuery] int count = 10, [FromQuery] string crtiteria = "ById")
        {
            _logger.LogInformation("Fetching sequences with index: {Index}, count: {Count}, criteria: {Criteria}", index, count, crtiteria);
            try
            {
                var result = await _service.GetAll(id, index, count);
                return Ok(result);
            }
            catch (ArgumentException ex)
            {
                _logger.LogError(ex, "Invalid parameters for fetching sequences");
                return BadRequest();
            }
        }

        /// <summary>
        /// Retrieves a sequence by its unique identifier.
        /// </summary>
        /// <param name="id">The unique identifier of the sequence to retrieve.</param>
        /// <returns>An IActionResult containing the sequence if found; otherwise, a 404 Not Found response.</returns>
        [HttpGet("{id}")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<IActionResult> GetSequenceById(long id)
        {
            _logger.LogInformation("Fetching sequence with id: {id}", id);
            try
            {
                var result = await _service.GetById(id);
                if (result == null) return NotFound("Sequence not found.");
                return Ok(result);
            }
            catch (ArgumentException ex)
            {
                _logger.LogError(ex, "Invalid ID parameter for fetching sequence");
                return BadRequest();
            }
        }

        /// <summary>
        /// Inserts a new sequence into the system.
        /// </summary>
        /// <remarks>This method requires the caller to be authorized with the "USER" role. The sequence
        /// data is provided in the request body as a <see cref="SequenceDto"/> object.</remarks>
        /// <param name="idSpectacle"></param>
        /// <param name="sequence">The sequence data to be inserted. The <paramref name="sequence"/> object must have an ID of 0 to indicate a
        /// new sequence.</param>
        /// <returns>An <see cref="IActionResult"/> representing the result of the operation: <list type="bullet">
        /// <item><description><see cref="StatusCodes.Status201Created"/> if the sequence is successfully
        /// created.</description></item> <item><description><see cref="StatusCodes.Status400BadRequest"/> if the
        /// sequence ID is not 0.</description></item> <item><description><see cref="StatusCodes.Status401Unauthorized"/>
        /// if the user is not authorized to perform this action.</description></item> <item><description><see
        /// cref="StatusCodes.Status500InternalServerError"/> if an unexpected error occurs.</description></item>
        /// </list></returns>
        [HttpPost]
        [ProducesResponseType(StatusCodes.Status201Created)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        public async Task<IActionResult> PostSequence([FromQuery] long? idSpectacle, [FromBody] SequenceDto sequence)
        {
            _logger.LogInformation("Inserting new sequence: {@Sequence}", sequence);
            try
            {
                var result = await _service.Insert(idSpectacle, sequence);
                if (result == null)
                {
                    return BadRequest("Sequence ID must be 0 for new sequences.");
                }
                return CreatedAtAction(nameof(GetSequence), new { id = result.Id }, result);
            }
            catch (ArgumentException ex)
            {
                _logger.LogError(ex, "Invalid sequence data for insertion");
                return BadRequest(ex.Message);
            }
        }

        /// <summary>
        /// Updates an existing sequence with the specified ID using the provided data.
        /// </summary>
        /// <remarks>This endpoint requires the user to have the "USER" role. The sequence data is provided
        /// in the request body,  and the sequence ID is specified as a query parameter.</remarks>
        /// <param name="idSequence">The unique identifier of the sequence to update.</param>
        /// <param name="sequence">The updated data for the sequence.</param>
        /// <returns>An <see cref="IActionResult"/> indicating the result of the operation: <list type="bullet">
        /// <item><description><see cref="StatusCodes.Status201Created"/> if the sequence was successfully
        /// updated.</description></item> <item><description><see cref="StatusCodes.Status404NotFound"/> if no fixture
        /// with the specified ID was found.</description></item> <item><description><see
        /// cref="StatusCodes.Status401Unauthorized"/> if the user is not authorized to perform this
        /// operation.</description></item> <item><description><see cref="StatusCodes.Status500InternalServerError"/> if
        /// an unexpected error occurs.</description></item> </list></returns>
        [HttpPut("{idSequence:long}")]
        [ProducesResponseType(StatusCodes.Status201Created)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        public async Task<IActionResult> PutSequence(long idSequence, [FromBody] SequenceDto sequence)
        {
            _logger.LogInformation("Updating sequence with ID: {Id}, New Data: {@Sequence}", idSequence, sequence);
            try
            {
                var result = await _service.Update(idSequence, sequence);
                if (result == null)
                {
                    return NotFound("Sequence not found.");
                }
                return Ok(result);
            }
            catch (ArgumentException ex)
            {
                _logger.LogError(ex, "Invalid sequence data for update");
                return BadRequest();
            }
        }

        /// <summary>
        /// Deletes a SequenceDto object by its ID.
        /// </summary>
        /// <remarks>This endpoint requires the user to be authorized with the "USER" role. </remarks>
        /// <param name="id"></param>
        /// <returns> A OK response if the sequence is deleted; otherwise, a NotFound response.
        /// </returns>
        [HttpDelete("{id}")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        public async Task<IActionResult> DeleteSequence(long id)
        {
            _logger.LogInformation("Deleting sequence with ID: {id}", id);
            try
            {
                bool success = await _service.Delete(id);
                if (!success)
                {
                    return NotFound("Sequence not found.");
                }
                return Ok();
            }
            catch (ArgumentException ex)
            {
                _logger.LogError(ex, "Invalid ID parameter for deleting sequence");
                return BadRequest();
            }
        }

        /// <summary>
        /// Returns the total number of sequences registered in the system.
        /// </summary>
        /// <remarks>This endpoint requires the user to be authorized with the "USER" role. </remarks>
        /// <returns>An <see cref="IActionResult"/> containing the sequence count.</returns>
        /// <response code="200">Count successfully retrieved.</response>
        [HttpGet("count/{IdSpectacle}")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        public async Task<IActionResult> GetSequenceCount(long idSpectacle)
        {
            _logger.LogInformation("Fetching the number of spectcle registered");
            try
            {
                var count = await _service.GetCount(idSpectacle);
                return Ok(count);
            }
            catch (ArgumentException ex)
            {
                _logger.LogError(ex, "Invalid spectacle ID for fetching sequence count");
                return BadRequest();
            }
        }

        /// <summary>
        /// Adds an existing scene to a specified sequence.
        /// </summary>
        /// <param name="idSequence">The identifier of the sequence to which the scene will be added.</param>
        /// <param name="idScene">The identifier of the scene to add to the sequence.</param>
        /// <returns>A 201 Created response with the new scene ID if successful; otherwise, a 400 Bad Request response if the
        /// input is invalid.</returns>
        [HttpPost("{idSequence}/scene")]
        [ProducesResponseType(StatusCodes.Status201Created)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        public async Task<IActionResult> PostSceneToSequence(long idSequence, [FromQuery] long idScene)
        {
            _logger.LogInformation("Adding new scene to scene {idScene} to a sequence {idSequence}", idScene, idSequence);
            try
            {
                var newSceneId = await _service.AddSceneToSequence(idSequence, idScene);
                return CreatedAtAction(nameof(GetSequenceById), new { id = idSequence }, new { SceneId = newSceneId });
            }
            catch (InvalidDataException ex)
            {
                _logger.LogError(ex, "Invalid data when adding scene to sequence");
                return BadRequest(ex.Message);
            }
        }

        /// <summary>
        /// Removes a specific scene from a sequence.
        /// </summary>
        /// <remarks>This endpoint requires the user to be authorized with the "USER" role. </remarks>
        /// <param name="idScene">Identifier of the scene</param>
        /// <returns>n <see cref="IActionResult"/> of wether the deletion worked or not</returns>
        [HttpDelete("scene/{idScene}")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<IActionResult> DeleteSceneFromSequences(long idScene)
        {
            _logger.LogInformation("Removing scene {IdScene} from sequences", idScene);
            try
            {
                bool success = await _service.RemoveSceneFromSequence(idScene);
                if (!success) return NotFound("Scene not linked to any sequence.");
                return Ok();
            }
            catch (ArgumentException ex)
            {
                _logger.LogError(ex, "Invalid scene ID for removing from sequence");
                return BadRequest();
            }
        }

        /// <summary>
        /// Updates the order of items within a sequence based on the provided list of IDs.
        /// </summary>
        /// <param name="idSequence">The identifier of the sequence to update.</param>
        /// <param name="orderedIds">A list of item IDs representing the new order.</param>
        /// <returns>An IActionResult indicating the result of the operation.</returns>
        [HttpPut("{idSequence}/reorder")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        public async Task<IActionResult> UpdateSequenceOrder(long idSequence, [FromBody] List<long> orderedIds)
        {
            _logger.LogInformation("Updating sequence order for sequence {IdSequence}", idSequence);
            try
            {
                await _service.UpdateSequenceOrder(idSequence, orderedIds);
                return Ok();
            }
            catch (InvalidDataException ex)
            {
                _logger.LogError(ex, "Invalid data when reordering sequence");
                return BadRequest(ex.Message);
            }
        }
    }
}
