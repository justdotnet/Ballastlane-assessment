using BallastLaneAssignment.Application.DTOs;
using BallastLaneAssignment.Application.Services;
using BallastLaneAssignment.Domain.Entities;
using BallastLaneAssignment.Domain.Interfaces;
using FluentAssertions;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Configuration.Memory;
using Moq;

namespace BallastLaneAssignment.Tests.Services;

public class UserServiceTests
{
    private readonly Mock<IUserRepository> _repoMock = new();
    private readonly IConfiguration _config;
    private readonly UserService _service;

    public UserServiceTests()
    {
        var inMemory = new Dictionary<string, string?>
        {
            ["Jwt:Key"] = "TestSuperSecretKeyThatIsLongEnough32Chars!",
            ["Jwt:Issuer"] = "TestIssuer",
            ["Jwt:Audience"] = "TestAudience"
        };
        _config = new ConfigurationBuilder().AddInMemoryCollection(inMemory).Build();
        _service = new UserService(_repoMock.Object, _config);
    }

    [Fact]
    public async Task RegisterAsync_ThrowsArgumentException_WhenEmailInvalid()
    {
        var dto = new RegisterDto { Username = "user", Email = "notanemail", Password = "Password1!" };

        var act = async () => await _service.RegisterAsync(dto);

        await act.Should().ThrowAsync<ArgumentException>().WithMessage("*email*");
    }

    [Fact]
    public async Task RegisterAsync_ThrowsArgumentException_WhenPasswordTooShort()
    {
        var dto = new RegisterDto { Username = "user", Email = "user@test.com", Password = "short" };

        var act = async () => await _service.RegisterAsync(dto);

        await act.Should().ThrowAsync<ArgumentException>().WithMessage("*8*");
    }

    [Fact]
    public async Task RegisterAsync_ThrowsInvalidOperationException_WhenEmailAlreadyUsed()
    {
        var dto = new RegisterDto { Username = "newuser", Email = "exists@test.com", Password = "Password1!" };
        _repoMock.Setup(r => r.GetByEmailAsync("exists@test.com"))
            .ReturnsAsync(new User { Id = Guid.NewGuid(), Email = "exists@test.com", Username = "old", PasswordHash = "h", CreatedAt = DateTime.UtcNow });

        var act = async () => await _service.RegisterAsync(dto);

        await act.Should().ThrowAsync<InvalidOperationException>().WithMessage("*Email*");
    }

    [Fact]
    public async Task RegisterAsync_ReturnsToken_WhenValidData()
    {
        var dto = new RegisterDto { Username = "newuser", Email = "new@test.com", Password = "Password1!" };
        _repoMock.Setup(r => r.GetByEmailAsync(It.IsAny<string>())).ReturnsAsync((User?)null);
        _repoMock.Setup(r => r.GetByUsernameAsync(It.IsAny<string>())).ReturnsAsync((User?)null);
        _repoMock.Setup(r => r.CreateAsync(It.IsAny<User>()))
            .ReturnsAsync((User u) => u);

        var result = await _service.RegisterAsync(dto);

        result.Token.Should().NotBeNullOrEmpty();
        result.User.Email.Should().Be("new@test.com");
    }

    [Fact]
    public async Task LoginAsync_ThrowsUnauthorized_WhenUserNotFound()
    {
        _repoMock.Setup(r => r.GetByEmailAsync(It.IsAny<string>())).ReturnsAsync((User?)null);

        var act = async () => await _service.LoginAsync(new LoginDto { Email = "no@test.com", Password = "pass" });

        await act.Should().ThrowAsync<UnauthorizedAccessException>();
    }

    [Fact]
    public async Task LoginAsync_ThrowsUnauthorized_WhenPasswordWrong()
    {
        var hash = BCrypt.Net.BCrypt.HashPassword("correctPassword");
        _repoMock.Setup(r => r.GetByEmailAsync("user@test.com"))
            .ReturnsAsync(new User { Id = Guid.NewGuid(), Email = "user@test.com", Username = "u", PasswordHash = hash, CreatedAt = DateTime.UtcNow });

        var act = async () => await _service.LoginAsync(new LoginDto { Email = "user@test.com", Password = "wrongPassword" });

        await act.Should().ThrowAsync<UnauthorizedAccessException>();
    }

    [Fact]
    public async Task LoginAsync_ReturnsToken_WhenCredentialsCorrect()
    {
        var password = "correctPassword123!";
        var hash = BCrypt.Net.BCrypt.HashPassword(password);
        var user = new User { Id = Guid.NewGuid(), Email = "user@test.com", Username = "u", PasswordHash = hash, CreatedAt = DateTime.UtcNow };
        _repoMock.Setup(r => r.GetByEmailAsync("user@test.com")).ReturnsAsync(user);

        var result = await _service.LoginAsync(new LoginDto { Email = "user@test.com", Password = password });

        result.Token.Should().NotBeNullOrEmpty();
        result.User.Email.Should().Be("user@test.com");
    }
}
