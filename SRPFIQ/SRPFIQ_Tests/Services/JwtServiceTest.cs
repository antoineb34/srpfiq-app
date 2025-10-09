using Microsoft.Extensions.Configuration;
using Moq;
using SRPFIQ_ApplicationCore.Entites;
using SRPFIQ_ApplicationCore.Services;

namespace SRPFIQ_Tests.Services
{

    [TestClass]
    public sealed class JwtServiceTest
    {
        [TestMethod]
        public void GenerateToken_WhenUserIsValid_ThenReturnsToken()
        {
            var mockConfig = new Mock<IConfiguration>();
            mockConfig.Setup(c => c["Jwt:Key"]).Returns("test-key-123456789012345678901234567890");
            mockConfig.Setup(c => c["Jwt:Issuer"]).Returns("test-issuer");
            mockConfig.Setup(c => c["Jwt:Audience"]).Returns("test-audience");

            var service = new JwtService(mockConfig.Object);

            var user = new User
            {
                ID = 1,
                UserName = "testuser",
                UserRoles = [new() { ID = 1, Name = "Admin" }]
            };

            var token = service.GenerateAccessToken(user);

            Assert.IsFalse(string.IsNullOrWhiteSpace(token.Token));
        }
    }
}