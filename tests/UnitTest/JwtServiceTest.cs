using Entities;
using Microsoft.Extensions.Configuration;
using RegieMaster.Services.Auth;
using System.Collections.Generic;
using System.IdentityModel.Tokens.Jwt;
using Xunit;

namespace UnitTest
{
    public class JwtServiceTest
    {
        private IConfiguration BuildConfig(Dictionary<string, string> kv)
            => new ConfigurationBuilder().AddInMemoryCollection(kv).Build();

        [Fact]
        public void ExpiresInSeconds_ReturnsConfiguredValue()
        {
            var config = BuildConfig(new Dictionary<string, string> { { "Jwt:ExpiresInSeconds", "123" }, { "Jwt:Key", "abc" } });
            var svc = new JwtService(config);
            Assert.Equal(123, svc.ExpiresInSeconds);
        }

        [Fact]
        public void GenerateAccessToken_ReturnsToken_AndContainsClaims()
        {
            var config = BuildConfig(new Dictionary<string, string>
            {
                { "Jwt:ExpiresInSeconds", "3600" },
                { "Jwt:Key", new string('K', 64) },
                { "Jwt:Issuer", "iss" },
                { "Jwt:Audience", "aud" }
            });

            var svc = new JwtService(config);
            var user = new UserEntity { Id = 42, Email = "u@x.com", IsAdmin = true };

            var token = svc.GenerateAccessToken(user);

            Assert.False(string.IsNullOrWhiteSpace(token));
            var parsed = new JwtSecurityTokenHandler().ReadJwtToken(token);
            Assert.Contains(parsed.Claims, c => c.Type == System.Security.Claims.ClaimTypes.Email && c.Value == "u@x.com");
            Assert.Contains(parsed.Claims, c => c.Type == System.Security.Claims.ClaimTypes.Role && c.Value == "ADMIN");
        }

        [Fact]
        public void GenerateAccessToken_Throws_WhenKeyMissing()
        {
            var config = BuildConfig(new Dictionary<string, string> { { "Jwt:ExpiresInSeconds", "10" } });
            var svc = new JwtService(config);
            var user = new UserEntity { Id = 1, Email = "a@b" };
            Assert.Throws<System.InvalidOperationException>(() => svc.GenerateAccessToken(user));
        }
    }
}
