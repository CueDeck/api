using Asp.Versioning;
using DTO;
using Microsoft.AspNetCore.Mvc;
using Shared;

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
    [Route("api/v{version:apiVersion}/users")]
    public class UserController(IGenericService<UserDto, UserDto> service, ILogger<UserController> logger) : ControllerBase
    {
        private readonly IGenericService<UserDto, UserDto> _service = service;
        private readonly ILogger<UserController> _logger = logger;
    }
}
