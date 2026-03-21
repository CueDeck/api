using System.Security.Claims;
using DTO.Auth;
using Entities;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Identity;
using IdentitySignInResult = Microsoft.AspNetCore.Identity.SignInResult;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;
using Moq;
using RegieMaster.Services.Auth;
using RegieMaster_API.Controllers;
using Xunit;

namespace UnitTest
{
    public class AuthControllerTest
    {
        private readonly Mock<UserManager<UserEntity>> _mockUserManager;
        private readonly Mock<SignInManager<UserEntity>> _mockSignInManager;
        private readonly Mock<ILogger<AuthController>> _mockLogger;
        private readonly AuthController _controller;

        public AuthControllerTest()
        {
            var userStoreMock = new Mock<IUserStore<UserEntity>>();
            _mockUserManager = new Mock<UserManager<UserEntity>>(userStoreMock.Object, null, null, null, null, null, null, null, null);

            _mockSignInManager = new Mock<SignInManager<UserEntity>>(
                _mockUserManager.Object,
                new Mock<IHttpContextAccessor>().Object,
                new Mock<IUserClaimsPrincipalFactory<UserEntity>>().Object,
                null, null, null, null);

            _mockLogger = new Mock<ILogger<AuthController>>();

            _controller = new AuthController(_mockUserManager.Object, _mockSignInManager.Object, _mockLogger.Object);
        }

        [Fact]
        public async Task Register_Succeeds_ReturnsOk()
        {
            var dto = new RegisterDto { Username = "u", Email = "a@a.com", Password = "P@ssw0rd" };
            _mockUserManager.Setup(m => m.CreateAsync(It.IsAny<UserEntity>(), dto.Password))
                .ReturnsAsync(IdentityResult.Success);
            _mockUserManager.Setup(m => m.GenerateEmailConfirmationTokenAsync(It.IsAny<UserEntity>()))
                .ReturnsAsync("token");

            var result = await _controller.Register(dto);

            Assert.IsType<OkResult>(result);
        }

        [Fact]
        public async Task Register_Fails_ReturnsBadRequest()
        {
            var dto = new RegisterDto { Username = "u", Email = "a@a.com", Password = "bad" };
            _mockUserManager.Setup(m => m.CreateAsync(It.IsAny<UserEntity>(), dto.Password))
                .ReturnsAsync(IdentityResult.Failed(new IdentityError { Description = "err" }));

            var result = await _controller.Register(dto);

            Assert.IsType<BadRequestObjectResult>(result);
        }

        [Fact]
        public async Task Login_UserNotFound_ReturnsUnauthorized()
        {
            var dto = new LoginDto { Email = "no@no.com", Password = "x" };
            _mockUserManager.Setup(m => m.FindByEmailAsync(dto.Email)).ReturnsAsync((UserEntity?)null);

            var jwtMock = new Mock<IJwtService>();
            var refreshMock = new Mock<IRefreshTokenService>();

            var result = await _controller.Login(dto, jwtMock.Object, refreshMock.Object);

            Assert.IsType<UnauthorizedResult>(result);
        }

        [Fact]
        public async Task Login_PasswordFail_ReturnsUnauthorized()
        {
            var dto = new LoginDto { Email = "u@u.com", Password = "x" };
            var user = new UserEntity { Id = 1, Email = dto.Email };
            _mockUserManager.Setup(m => m.FindByEmailAsync(dto.Email)).ReturnsAsync(user);
            _mockSignInManager.Setup(s => s.PasswordSignInAsync(user, dto.Password, false, true))
                .ReturnsAsync(IdentitySignInResult.Failed);

            var jwtMock = new Mock<IJwtService>();
            var refreshMock = new Mock<IRefreshTokenService>();

            var result = await _controller.Login(dto, jwtMock.Object, refreshMock.Object);

            Assert.IsType<UnauthorizedResult>(result);
        }

        [Fact]
        public async Task Login_Succeeds_ReturnsTokenDto()
        {
            var dto = new LoginDto { Email = "u@u.com", Password = "x" };
            var user = new UserEntity { Id = 1, Email = dto.Email };
            _mockUserManager.Setup(m => m.FindByEmailAsync(dto.Email)).ReturnsAsync(user);
            _mockSignInManager.Setup(s => s.PasswordSignInAsync(user, dto.Password, false, true))
                .ReturnsAsync(IdentitySignInResult.Success);

            var jwtMock = new Mock<IJwtService>();
            jwtMock.Setup(j => j.GenerateAccessToken(user)).Returns("access");
            jwtMock.SetupGet(j => j.ExpiresInSeconds).Returns(3600);

            var refreshMock = new Mock<IRefreshTokenService>();
            refreshMock.Setup(r => r.GenerateAsync(user)).ReturnsAsync("refresh");

            var result = await _controller.Login(dto, jwtMock.Object, refreshMock.Object);

            var ok = Assert.IsType<OkObjectResult>(result);
            var token = Assert.IsType<TokenDto>(ok.Value);
            Assert.Equal("access", token.AccessToken);
            Assert.Equal("refresh", token.RefreshToken);
        }

        [Fact]
        public async Task Refresh_InvalidToken_ReturnsUnauthorized()
        {
            var dto = new RefreshTokenDto { RefreshToken = "t" };
            var refreshMock = new Mock<IRefreshTokenService>();
            refreshMock.Setup(r => r.ValidateAsync(dto.RefreshToken)).ReturnsAsync((UserEntity?)null);
            var jwtMock = new Mock<IJwtService>();

            var result = await _controller.Refresh(dto, jwtMock.Object, refreshMock.Object);

            Assert.IsType<UnauthorizedResult>(result);
        }

        [Fact]
        public async Task Refresh_Succeeds_ReturnsTokenDto()
        {
            var dto = new RefreshTokenDto { RefreshToken = "t" };
            var user = new UserEntity { Id = 1, Email = "a@a.com" };
            var refreshMock = new Mock<IRefreshTokenService>();
            refreshMock.Setup(r => r.ValidateAsync(dto.RefreshToken)).ReturnsAsync(user);
            refreshMock.Setup(r => r.RotateAsync(dto.RefreshToken)).ReturnsAsync("newRefresh");

            var jwtMock = new Mock<IJwtService>();
            jwtMock.Setup(j => j.GenerateAccessToken(user)).Returns("access");
            jwtMock.SetupGet(j => j.ExpiresInSeconds).Returns(123);

            var result = await _controller.Refresh(dto, jwtMock.Object, refreshMock.Object);

            var ok = Assert.IsType<OkObjectResult>(result);
            var token = Assert.IsType<TokenDto>(ok.Value);
            Assert.Equal("access", token.AccessToken);
            Assert.Equal("newRefresh", token.RefreshToken);
            Assert.Equal(123, token.ExpiresIn);
        }

        [Fact]
        public async Task ConfirmEmail_NotFound_ReturnsNotFound()
        {
            var dto = new ConfirmEmailDto { UserId = 99, Token = "t" };
            _mockUserManager.Setup(m => m.FindByIdAsync(dto.UserId.ToString())).ReturnsAsync((UserEntity?)null);

            var result = await _controller.ConfirmEmail(dto);

            Assert.IsType<NotFoundResult>(result);
        }

        [Fact]
        public async Task ConfirmEmail_Fails_ReturnsBadRequest()
        {
            var dto = new ConfirmEmailDto { UserId = 1, Token = "t" };
            var user = new UserEntity { Id = 1 };
            _mockUserManager.Setup(m => m.FindByIdAsync(dto.UserId.ToString())).ReturnsAsync(user);
            _mockUserManager.Setup(m => m.ConfirmEmailAsync(user, dto.Token))
                .ReturnsAsync(IdentityResult.Failed(new IdentityError { Description = "err" }));

            var result = await _controller.ConfirmEmail(dto);

            Assert.IsType<BadRequestObjectResult>(result);
        }

        [Fact]
        public async Task ConfirmEmail_Succeeds_ReturnsOk()
        {
            var dto = new ConfirmEmailDto { UserId = 1, Token = "t" };
            var user = new UserEntity { Id = 1 };
            _mockUserManager.Setup(m => m.FindByIdAsync(dto.UserId.ToString())).ReturnsAsync(user);
            _mockUserManager.Setup(m => m.ConfirmEmailAsync(user, dto.Token))
                .ReturnsAsync(IdentityResult.Success);

            var result = await _controller.ConfirmEmail(dto);

            Assert.IsType<OkResult>(result);
        }

        [Fact]
        public async Task Me_ReturnsUserId()
        {
            var claims = new ClaimsPrincipal(new ClaimsIdentity(new[] { new Claim(ClaimTypes.NameIdentifier, "42") }));
            _controller.ControllerContext = new ControllerContext { HttpContext = new DefaultHttpContext { User = claims } };

            var result = await _controller.Me();

            var ok = Assert.IsType<OkObjectResult>(result);
            var val = ok.Value;
            var prop = val.GetType().GetProperty("id");
            Assert.NotNull(prop);
            var idVal = prop.GetValue(val);
            Assert.Equal("42", idVal?.ToString());
        }
    }
}
