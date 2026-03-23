using System.Security.Claims;
using DTO.Auth;
using DTO;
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

        [Fact]
        public async Task ResendConfirmationEmail_UserNull_ReturnsOk()
        {
            var dto = new ForgotPasswordDto { Email = "no@no.com" };
            _mockUserManager.Setup(m => m.FindByEmailAsync(dto.Email)).ReturnsAsync((UserEntity?)null);

            var result = await _controller.ResendConfirmationEmail(dto);

            Assert.IsType<OkResult>(result);
        }

        [Fact]
        public async Task ResendConfirmationEmail_UserExists_ReturnsOk()
        {
            var dto = new ForgotPasswordDto { Email = "a@a.com" };
            var user = new UserEntity { Id = 7, Email = dto.Email };
            _mockUserManager.Setup(m => m.FindByEmailAsync(dto.Email)).ReturnsAsync(user);
            _mockUserManager.Setup(m => m.GenerateEmailConfirmationTokenAsync(user)).ReturnsAsync("token");

            var result = await _controller.ResendConfirmationEmail(dto);

            Assert.IsType<OkResult>(result);
        }

        [Fact]
        public async Task ForgotPassword_UserNull_ReturnsOk()
        {
            var dto = new ForgotPasswordDto { Email = "no@no.com" };
            _mockUserManager.Setup(m => m.FindByEmailAsync(dto.Email)).ReturnsAsync((UserEntity?)null);

            var result = await _controller.ForgotPassword(dto);

            Assert.IsType<OkResult>(result);
        }

        [Fact]
        public async Task ForgotPassword_UserExists_ReturnsOk()
        {
            var dto = new ForgotPasswordDto { Email = "a@a.com" };
            var user = new UserEntity { Id = 8, Email = dto.Email };
            _mockUserManager.Setup(m => m.FindByEmailAsync(dto.Email)).ReturnsAsync(user);
            _mockUserManager.Setup(m => m.GeneratePasswordResetTokenAsync(user)).ReturnsAsync("tok");

            var result = await _controller.ForgotPassword(dto);

            Assert.IsType<OkResult>(result);
        }

        [Fact]
        public async Task ResetPassword_UserNull_ReturnsOk()
        {
            var dto = new ResetPasswordDto { Email = "no@no.com", Token = "t", NewPassword = "p" };
            _mockUserManager.Setup(m => m.FindByEmailAsync(dto.Email)).ReturnsAsync((UserEntity?)null);

            var result = await _controller.ResetPassword(dto);

            Assert.IsType<OkResult>(result);
        }

        [Fact]
        public async Task ResetPassword_Fails_ReturnsBadRequest()
        {
            var dto = new ResetPasswordDto { Email = "a@a.com", Token = "t", NewPassword = "p" };
            var user = new UserEntity { Id = 9, Email = dto.Email };
            _mockUserManager.Setup(m => m.FindByEmailAsync(dto.Email)).ReturnsAsync(user);
            _mockUserManager.Setup(m => m.ResetPasswordAsync(user, dto.Token, dto.NewPassword))
                .ReturnsAsync(IdentityResult.Failed(new IdentityError { Description = "err" }));

            var result = await _controller.ResetPassword(dto);

            Assert.IsType<BadRequestObjectResult>(result);
        }

        [Fact]
        public async Task ResetPassword_Succeeds_ReturnsOk()
        {
            var dto = new ResetPasswordDto { Email = "a@a.com", Token = "t", NewPassword = "p" };
            var user = new UserEntity { Id = 9, Email = dto.Email };
            _mockUserManager.Setup(m => m.FindByEmailAsync(dto.Email)).ReturnsAsync(user);
            _mockUserManager.Setup(m => m.ResetPasswordAsync(user, dto.Token, dto.NewPassword))
                .ReturnsAsync(IdentityResult.Success);

            var result = await _controller.ResetPassword(dto);

            Assert.IsType<OkResult>(result);
        }

        [Fact]
        public async Task Manage2Fa_UserNull_ReturnsUnauthorized()
        {
            var dto = new TwoFactorDto();
            _mockUserManager.Setup(m => m.GetUserAsync(It.IsAny<System.Security.Claims.ClaimsPrincipal>())).ReturnsAsync((UserEntity?)null);

            var result = await _controller.Manage2Fa(dto);

            Assert.IsType<UnauthorizedResult>(result);
        }

        [Fact]
        public async Task Manage2Fa_UserExists_ReturnsOk()
        {
            var dto = new TwoFactorDto();
            var user = new UserEntity { Id = 10 };
            _mockUserManager.Setup(m => m.GetUserAsync(It.IsAny<System.Security.Claims.ClaimsPrincipal>())).ReturnsAsync(user);

            // set a user principal so GetUserAsync receives something
            var claims = new System.Security.Claims.ClaimsPrincipal(new System.Security.Claims.ClaimsIdentity());
            _controller.ControllerContext = new ControllerContext { HttpContext = new DefaultHttpContext { User = claims } };

            var result = await _controller.Manage2Fa(dto);

            Assert.IsType<OkResult>(result);
        }

        [Fact]
        public async Task GetManageInfo_UserNull_ReturnsUnauthorized()
        {
            _mockUserManager.Setup(m => m.GetUserAsync(It.IsAny<System.Security.Claims.ClaimsPrincipal>())).ReturnsAsync((UserEntity?)null);
            var claims = new System.Security.Claims.ClaimsPrincipal(new System.Security.Claims.ClaimsIdentity());
            _controller.ControllerContext = new ControllerContext { HttpContext = new DefaultHttpContext { User = claims } };

            var result = await _controller.GetManageInfo();

            Assert.IsType<UnauthorizedResult>(result);
        }

        [Fact]
        public async Task GetManageInfo_UserExists_ReturnsOk()
        {
            var user = new UserEntity { Id = 11, Email = "a@a.com", UserName = "u", PasswordHash = "h" };
            _mockUserManager.Setup(m => m.GetUserAsync(It.IsAny<System.Security.Claims.ClaimsPrincipal>())).ReturnsAsync(user);
            var claims = new System.Security.Claims.ClaimsPrincipal(new System.Security.Claims.ClaimsIdentity());
            _controller.ControllerContext = new ControllerContext { HttpContext = new DefaultHttpContext { User = claims } };

            var result = await _controller.GetManageInfo();

            var ok = Assert.IsType<OkObjectResult>(result);
            Assert.NotNull(ok.Value);
        }

        [Fact]
        public async Task UpdateManageInfo_UserNull_ReturnsUnauthorized()
        {
            _mockUserManager.Setup(m => m.GetUserAsync(It.IsAny<System.Security.Claims.ClaimsPrincipal>())).ReturnsAsync((UserEntity?)null);
            var claims = new System.Security.Claims.ClaimsPrincipal(new System.Security.Claims.ClaimsIdentity());
            _controller.ControllerContext = new ControllerContext { HttpContext = new DefaultHttpContext { User = claims } };

            var result = await _controller.UpdateManageInfo(new DTO.UserDto());
            Assert.IsType<UnauthorizedResult>(result);
        }

        [Fact]
        public async Task UpdateManageInfo_UpdateFails_ReturnsBadRequest()
        {
            var user = new UserEntity { Id = 12, Email = "b@b.com", UserName = "u" };
            _mockUserManager.Setup(m => m.GetUserAsync(It.IsAny<System.Security.Claims.ClaimsPrincipal>())).ReturnsAsync(user);
            _mockUserManager.Setup(m => m.UpdateAsync(It.IsAny<UserEntity>())).ReturnsAsync(IdentityResult.Failed(new IdentityError { Description = "err" }));
            var claims = new System.Security.Claims.ClaimsPrincipal(new System.Security.Claims.ClaimsIdentity());
            _controller.ControllerContext = new ControllerContext { HttpContext = new DefaultHttpContext { User = claims } };

            var result = await _controller.UpdateManageInfo(new DTO.UserDto { UserName = "new", Email = user.Email });
            Assert.IsType<BadRequestObjectResult>(result);
        }

        [Fact]
        public async Task UpdateManageInfo_Succeeds_ReturnsOk()
        {
            var user = new UserEntity { Id = 13, Email = "c@c.com", UserName = "u", PasswordHash = "h" };
            _mockUserManager.Setup(m => m.GetUserAsync(It.IsAny<System.Security.Claims.ClaimsPrincipal>())).ReturnsAsync(user);
            _mockUserManager.Setup(m => m.UpdateAsync(It.IsAny<UserEntity>()))
                .Callback<UserEntity>(u => { u.Email ??= "fixed@t.local"; u.PasswordHash ??= "h"; u.UserName ??= "u"; })
                .ReturnsAsync(IdentityResult.Success);
            var claims = new System.Security.Claims.ClaimsPrincipal(new System.Security.Claims.ClaimsIdentity());
            _controller.ControllerContext = new ControllerContext { HttpContext = new DefaultHttpContext { User = claims } };

            var result = await _controller.UpdateManageInfo(new DTO.UserDto { UserName = "new" });
            var ok = Assert.IsType<OkObjectResult>(result);
            Assert.NotNull(ok.Value);
        }

        [Fact]
        public async Task UpdateManageInfo_NullUserName_PreservesExistingUserName()
        {
            var user = new UserEntity { Id = 14, Email = "d@d.com", UserName = "orig", PasswordHash = "h" };
            _mockUserManager.Setup(m => m.GetUserAsync(It.IsAny<System.Security.Claims.ClaimsPrincipal>())).ReturnsAsync(user);
            _mockUserManager.Setup(m => m.UpdateAsync(It.IsAny<UserEntity>()))
                .Callback<UserEntity>(u => { /* ensure UserName preserved */ })
                .ReturnsAsync(IdentityResult.Success);

            var claims = new System.Security.Claims.ClaimsPrincipal(new System.Security.Claims.ClaimsIdentity());
            _controller.ControllerContext = new ControllerContext { HttpContext = new DefaultHttpContext { User = claims } };

            var result = await _controller.UpdateManageInfo(new DTO.UserDto { Email = "updated@d.com" });

            var ok = Assert.IsType<OkObjectResult>(result);
            // Verify the update was called with same UserName
            _mockUserManager.Verify(m => m.UpdateAsync(It.Is<UserEntity>(u => u.UserName == "orig")), Times.Once);
            Assert.NotNull(ok.Value);
        }
    }
}
