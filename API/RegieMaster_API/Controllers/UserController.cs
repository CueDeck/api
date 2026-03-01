using Asp.Versioning;
using DTO;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Authorization.Infrastructure;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Mvc;
using RegieMaster.Services.Interfaces;
using System.Net;
using System.Numerics;
using System.Security.Claims;

namespace RegieMaster_API.Controllers
{
    /// <summary>
    /// Admin controller for all user operations.
    /// </summary>
    /// <remarks>
    /// Initializes a new instance of the <see cref="UserController"/> class.
    /// </remarks>
    /// <param name="service">The service used to manage <see cref="UserDto"/> objects. This service provides the core business logic
    /// for user-related operations.</param>
    /// <param name="logger">The logger instance used to log diagnostic and operational information for the controller.</param>
    [ApiController]
    [ApiVersion("2.0")]
    [Route("api/v{version:apiVersion}/user")]
    public class UserController(IUserService service, ILogger<UserController> logger) : ControllerBase
    {
        private readonly IUserService _service = service;
        private readonly ILogger<UserController> _logger = logger;

        /// <summary>
        /// Retrieves a paginated list of users.
        /// </summary>
        /// <param name="index">The zero-based index of the first item to retrieve.</param>
        /// <param name="count">The maximum number of items to retrieve.</param>
        /// <returns>An IActionResult containing the paginated list of items.</returns>
        [HttpGet]
        [Authorize(Roles = "ADMIN")]
        public async Task<IActionResult> GetAll(int index = 0, int count = 10)
        {
            try
            {
                var result = await _service.GetAll(0, index, count);
                _logger.LogTrace("Retrieved {Count} users starting from index {Index}.", result.Items.Count(), index);
                return Ok(result);
            }
            catch (ArgumentException ex)
            {
                _logger.LogError(ex, "Invalid pagination parameters: index={Index}, count={Count}.", index, count);
                return BadRequest();
            }
        }

        /// <summary>
        /// Retrieves a user by their unique identifier.
        /// </summary>
        /// <param name="id">The unique identifier of the user to retrieve.</param>
        /// <returns>An IActionResult containing the user if found; otherwise, a NotFound result.</returns>
        [Authorize(Roles = "ADMIN")]
        [HttpGet("{id}")]
        [Authorize(Roles = "ADMIN")]
        public async Task<IActionResult> GetById(long id)
        {
            try
            {

                var user = await _service.GetById(id);
                if (user == null)
                {
                    _logger.LogError("User with ID {UserId} not found.", id);
                    return NotFound();
                }
                _logger.LogTrace("User with ID {UserId} retrieved successfully.", id);
                return Ok(user);
            }
            catch (ArgumentException ex)
            {
                _logger.LogError(ex, "Invalid user ID: {UserId}.", id);
                return BadRequest();
            }
        }

        /// <summary>
        /// Creates a new user with the provided data.
        /// </summary>
        /// <param name="dto">The user data transfer object containing information for the new user.</param>
        /// <returns>A 201 Created response with the created user if successful; otherwise, a 400 Bad Request response.</returns>
        [HttpPost]
        [Authorize(Roles = "ADMIN")]
        public async Task<IActionResult> Create([FromBody] UserDto dto)
        {
            try
            {
                var user = await _service.Insert(null, dto);
                if (user == null)
                {
                    _logger.LogError("Unable to create user. Verify that the email address is unique and that the password complies with the rules.");
                    return BadRequest();
                }
                _logger.LogTrace("User created with ID {UserId}", user.Id);
                return CreatedAtAction(nameof(GetById), new { id = user.Id }, user);
            }
            catch (ArgumentException ex)
            {
                _logger.LogError(ex, "Invalid user data provided for creation.");
                return BadRequest();
            }
        }

        /// <summary>
        /// Updates an existing user with the specified ID using the provided data.
        /// </summary>
        /// <param name="id">The ID of the user to update.</param>
        /// <param name="dto">The data to update the user with.</param>
        /// <returns>An IActionResult containing the updated user or a NotFound result if the user does not exist.</returns>
        [Authorize(Roles = "ADMIN")]
        [HttpPut("{id}")]
        [Authorize(Roles = "ADMIN")]
        public async Task<IActionResult> Update(long id, [FromBody] UserDto dto)
        {
            try
            {

                var user = await _service.Update(id, dto);
                if (user == null)
                {
                    _logger.LogError("Unable to update user with ID {UserId}. User not found.", id);
                    return NotFound();
                }
                _logger.LogTrace("User with ID {UserId} updated successfully.", id);
                return Ok(user);
            }
            catch (ArgumentException ex)
            {
                _logger.LogError(ex, "Invalid user data provided for update of user with ID {UserId}.", id);
                return BadRequest();
            }
        }

        /// <summary>
        /// Deletes the resource with the specified identifier.
        /// </summary>
        /// <param name="id">The identifier of the resource to delete.</param>
        /// <returns>No content if the resource was deleted; NotFound if the resource does not exist.</returns>
        [HttpDelete("{id}")]
        [Authorize(Roles = "ADMIN")]
        public async Task<IActionResult> Delete(long id)
        {
            try
            {
                var success = await _service.Delete(id);
                if (!success)
                {
                    _logger.LogError("Unable to delete user with ID {UserId}. User not found.", id);
                    return NotFound();
                }
                _logger.LogTrace("User with ID {UserId} deleted successfully.", id);
                return NoContent();
            }
            catch (ArgumentException ex)
            {
                _logger.LogError(ex, "Invalid user ID provided for deletion: {UserId}.", id);
                return BadRequest();
            }
        }

        /// <summary>
        /// Retrieves the authenticated user's identifier.
        /// </summary>
        /// <returns>An HTTP 200 response containing the user's ID.</return
        [HttpGet("me")]
        [Authorize(Roles = "USER")]
        public async Task<IActionResult> Me()
        {
            string? id = User.FindFirstValue(ClaimTypes.NameIdentifier);
            try
            {
                long.TryParse(id, out var userId);
                var user = await _service.GetById(userId);
                if (user == null)
                {
                    _logger.LogError("User with ID {UserId} not found.", id);
                    return NotFound();
                }
                _logger.LogTrace("User with ID {UserId} retrieved successfully.", id);
                return Ok(user);
            }
            catch (ArgumentException ex)
            {
                _logger.LogError(ex, "Invalid user ID: {UserId}.", id);
                return BadRequest();
            }
        }

        [HttpPost("url")]
        public async Task<IActionResult> addServer(string email, string url)
        {
            try
            {
                await _service.AddServer(email, url);
                return Ok();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "An error append");
                return BadRequest(ex);
            }
        }
    }
}