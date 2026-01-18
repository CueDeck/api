using Asp.Versioning;
using DTO;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Mvc;
using RegieMaster.Services.Interfaces;
using System.Net;
using System.Numerics;

namespace RegieMaster_API.Controllers
{
    /// <summary>
    /// Controller for all user operations.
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
    // [Authorize(Roles = "ADMIN")]
    public class UserController(IUserService service, ILogger<UserController> logger) : ControllerBase
    {
        private readonly IUserService _service = service;
        private readonly ILogger<UserController> _logger = logger;

        [HttpGet]
        public async Task<IActionResult> GetAll(int index = 0, int count = 10)
        {
            var result = await _service.GetAll(0, index, count);
            return Ok(result);
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(long id)
        {
            var user = await _service.GetById(id);
            if (user == null) return NotFound();
            return Ok(user);
        }

        [HttpPost]
        public async Task<IActionResult> Create([FromBody] UserDto dto)
        {
            var user = await _service.Insert(null, dto);
            if (user == null)
            {
                return BadRequest("Unable to create user.Verify that the email address is unique and that the password complies with the rules.");
            }
            return CreatedAtAction(nameof(GetById), new { id = user.Id }, user);
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> Update(long id, [FromBody] UserDto dto)
        {
            var user = await _service.Update(id, dto);
            if (user == null) return NotFound();
            return Ok(user);
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(long id)
        {
            var success = await _service.Delete(id);
            if (!success) return NotFound();
            return NoContent();
        }
    }
}