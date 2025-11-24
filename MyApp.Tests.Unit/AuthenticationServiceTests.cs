using Moq;

public class AuthenticationServiceTests
{
    [Fact]
    public async Task Authenticate_ReturnsUser_WhenCredentialsAreValid()
    {
        var userRepoMock = new Mock<IUserRepository>();
        userRepoMock.Setup(r => r.GetByEmailAsync("test@example.com"))
            .ReturnsAsync(new User
            {
                Id = 1,
                Email = "test@example.com",
                PasswordHash = "hashed123"
            });

        var hasherMock = new Mock<IPasswordHasher>();
        hasherMock.Setup(h => h.Verify("123", "hashed123"))
            .Returns(true);

        var svc = new AuthenticationService(userRepoMock.Object, hasherMock.Object);

        var result = await svc.AuthenticateAsync("test@example.com", "123");

        Assert.NotNull(result);
        Assert.Equal("test@example.com", result.Email);
    }
}
