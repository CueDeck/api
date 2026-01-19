using Asp.Versioning;
using DTO;
using DTO.Auth;
using Entities;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.UI.Services;
using Microsoft.AspNetCore.Mvc;
using RegieMaster.Services.Auth;
using RegieMaster.Services.Mappers;
using System.Security.Claims;

namespace RegieMaster_API.Controllers
{
    /// <summary>
    /// Handles authentication-related API requests such as user sign-in and registration.
    /// </summary>
    /// <remarks>
    /// Initializes a new instance of the AuthController class with user management, sign-in management, and logging
    /// services.
    /// </remarks>
    /// <param name="userManager">Provides user management operations.</param>
    /// <param name="signInManager">Handles user sign-in functionality.</param>
    /// <param name="logger">Supplies logging capabilities for the controller.</param>
    [ApiController]
    [ApiVersion("2.0")]
    [Route("api/v{version:apiVersion}/auth")]
    //[Authorize(Roles = "ADMIN")]
    public class AuthController(UserManager<UserEntity> userManager, SignInManager<UserEntity> signInManager, ILogger<AuthController> logger
            //IEmailSender emailSender
            ) : ControllerBase
    {
        private readonly UserManager<UserEntity> _userManager = userManager;
        private readonly SignInManager<UserEntity> _signInManager = signInManager;
        private readonly ILogger<AuthController> _logger = logger;

        [HttpPost("register")]
        public async Task<IActionResult> Register([FromBody]RegisterDto dto)
        {
            var user = new UserEntity
            {
                UserName = dto.Username,
                Email = dto.Email
            };

            var result = await _userManager.CreateAsync(user, dto.Password);

            if (!result.Succeeded)
            {
                _logger.LogError("User registration failed: {Errors}", string.Join(", ", result.Errors.Select(e => e.Description)));
                return BadRequest(result.Errors);
            }

            var token = await _userManager.GenerateEmailConfirmationTokenAsync(user);

            return Ok();
        }

        [HttpPost("login")]
        public async Task<IActionResult> Login(
            LoginDto dto,
            [FromServices] IJwtService jwt,
            [FromServices] IRefreshTokenService refreshTokens)
        {
            var user = await _userManager.FindByEmailAsync(dto.Email);
            if (user == null)
                return Unauthorized();

            var result = await _signInManager.PasswordSignInAsync(
                user,
                dto.Password,
                false,
                true);
            _logger.LogInformation("Login result: Succeeded={Succeeded}, IsLockedOut={IsLockedOut}, IsNotAllowed={IsNotAllowed}, RequiresTwoFactor={RequiresTwoFactor}",
    result.Succeeded, result.IsLockedOut, result.IsNotAllowed, result.RequiresTwoFactor);

            if (!result.Succeeded)
                return Unauthorized();

            return Ok(new TokenDto
            {
                AccessToken = jwt.GenerateAccessToken(user),
                RefreshToken = await refreshTokens.GenerateAsync(user),
                ExpiresIn = jwt.ExpiresInSeconds
            });
        }


        [HttpPost("refresh")]
        public async Task<IActionResult> Refresh(
            RefreshTokenDto dto,
            [FromServices] IJwtService jwt,
            [FromServices] IRefreshTokenService refreshTokens)
        {
            var user = await refreshTokens.ValidateAsync(dto.RefreshToken);
            if (user == null)
                return Unauthorized();

            return Ok(new TokenDto
            {
                AccessToken = jwt.GenerateAccessToken(user),
                RefreshToken = await refreshTokens.RotateAsync(dto.RefreshToken),
                ExpiresIn = jwt.ExpiresInSeconds
            });
        }


        [HttpGet("confirmEmail")]
        public async Task<IActionResult> ConfirmEmail([FromQuery] ConfirmEmailDto dto)
        {
            var user = await _userManager.FindByIdAsync(dto.UserId.ToString());
            if (user == null)
                return NotFound();

            var result = await _userManager.ConfirmEmailAsync(user, dto.Token);
            if (!result.Succeeded)
                return BadRequest(result.Errors.Select(e => e.Description));

            return Ok();
        }

        [HttpPost("resendConfirmationEmail")]
        public async Task<IActionResult> ResendConfirmationEmail(ForgotPasswordDto dto)
        {
            var user = await _userManager.FindByEmailAsync(dto.Email);
            if (user == null)
                return Ok(); // volontairement neutre

            var token = await _userManager.GenerateEmailConfirmationTokenAsync(user);

            return Ok();
        }

        [HttpPost("forgotPassword")]
        public async Task<IActionResult> ForgotPassword(ForgotPasswordDto dto)
        {
            var user = await _userManager.FindByEmailAsync(dto.Email);
            if (user == null)
                return Ok(); // anti user enumeration

            var token = await _userManager.GeneratePasswordResetTokenAsync(user);

            return Ok();
        }

        [HttpPost("resetPassword")]
        public async Task<IActionResult> ResetPassword(ResetPasswordDto dto)
        {
            var user = await _userManager.FindByEmailAsync(dto.Email);
            if (user == null)
                return Ok();

            var result = await _userManager.ResetPasswordAsync(
                user,
                dto.Token,
                dto.NewPassword);

            if (!result.Succeeded)
                return BadRequest(result.Errors.Select(e => e.Description));

            return Ok();
        }

        [HttpPost("manage/2fa")]
        [Authorize]
        public async Task<IActionResult> Manage2Fa(TwoFactorDto dto)
        {
            var user = await _userManager.GetUserAsync(User);
            if (user == null)
                return Unauthorized();

            return Ok();
        }

        [HttpGet("manage/info")]
        [Authorize]
        public async Task<IActionResult> GetManageInfo()
        {
            var user = await _userManager.GetUserAsync(User);
            if (user == null)
                return Unauthorized();

            return Ok(UserMapper.ToDto(user));
        }

        [HttpPost("manage/info")]
        [Authorize]
        public async Task<IActionResult> UpdateManageInfo(UserDto dto)
        {
            var user = await _userManager.GetUserAsync(User);
            if (user == null)
                return Unauthorized();

            user.UserName = dto.UserName ?? user.UserName;
            user.Email = dto.Email;

            var result = await _userManager.UpdateAsync(user);
            if (!result.Succeeded)
                return BadRequest(result.Errors.Select(e => e.Description));

            return Ok(UserMapper.ToDto(user));
        }

        [HttpGet("me")]
        [Authorize]
        public async Task<IActionResult> Me()
        {
            return Ok(new
            {
                id = User.FindFirstValue(ClaimTypes.NameIdentifier)
            });
        }
    }
}