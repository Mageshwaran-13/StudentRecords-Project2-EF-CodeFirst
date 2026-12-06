using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.Configuration;
using Moq;
using StudentRecords.API.DTOs;
using StudentRecords.API.Models;
using StudentRecords.API.Repositories;
using StudentRecords.API.Services;
using Xunit;

namespace StudentRecords.API.Tests.Services;

public class AuthServiceTests
{
    private readonly Mock<IUserRepository> _userRepository = new();
    private readonly AuthService _authService;

    public AuthServiceTests()
    {
        _authService = new AuthService(_userRepository.Object, CreateConfiguration());
    }

    [Fact]
    public async Task RegisterAsync_WithNewEmail_CreatesUserAndReturnsToken()
    {
        // Arrange
        _userRepository
            .Setup(repository => repository.EmailExistsAsync("newstudent@example.com"))
            .ReturnsAsync(false);
        _userRepository
            .Setup(repository => repository.AddAsync(It.IsAny<User>()))
            .ReturnsAsync((User user) =>
            {
                user.UserId = 10;
                return user;
            });

        var request = new RegisterRequest
        {
            Name = "New Student",
            DOB = new DateTime(2004, 1, 15),
            Designation = "Student",
            Email = "newstudent@example.com",
            Password = "Student@123"
        };

        // Act
        var response = await _authService.RegisterAsync(request);

        // Assert
        Assert.Equal(10, response.UserId);
        Assert.Equal("newstudent@example.com", response.Email);
        Assert.Equal("Student", response.Designation);
        Assert.False(string.IsNullOrWhiteSpace(response.Token));
        _userRepository.Verify(repository => repository.AddAsync(
            It.Is<User>(user =>
                user.Email == request.Email &&
                user.PasswordHash != request.Password &&
                !string.IsNullOrWhiteSpace(user.PasswordHash))), Times.Once);
    }

    [Fact]
    public async Task RegisterAsync_WithExistingEmail_ThrowsInvalidOperationException()
    {
        // Arrange
        _userRepository
            .Setup(repository => repository.EmailExistsAsync("existing@example.com"))
            .ReturnsAsync(true);

        var request = new RegisterRequest
        {
            Name = "Existing User",
            DOB = new DateTime(2000, 2, 2),
            Designation = "Student",
            Email = "existing@example.com",
            Password = "Password@123"
        };

        // Act + Assert
        await Assert.ThrowsAsync<InvalidOperationException>(
            () => _authService.RegisterAsync(request));

        _userRepository.Verify(
            repository => repository.AddAsync(It.IsAny<User>()), Times.Never);
    }

    [Fact]
    public async Task LoginAsync_WithValidCredentials_ReturnsJwtToken()
    {
        // Arrange
        var user = CreateUserWithPassword("teacher@example.com", "Teacher@123", "Teacher");
        _userRepository
            .Setup(repository => repository.GetByEmailAsync(user.Email))
            .ReturnsAsync(user);

        var request = new LoginRequest
        {
            Email = user.Email,
            Password = "Teacher@123"
        };

        // Act
        var response = await _authService.LoginAsync(request);

        // Assert
        Assert.Equal(user.UserId, response.UserId);
        Assert.Equal("Teacher", response.Designation);
        Assert.False(string.IsNullOrWhiteSpace(response.Token));
    }

    [Fact]
    public async Task LoginAsync_WithIncorrectPassword_ThrowsUnauthorizedAccessException()
    {
        // Arrange
        var user = CreateUserWithPassword("teacher@example.com", "Teacher@123", "Teacher");
        _userRepository
            .Setup(repository => repository.GetByEmailAsync(user.Email))
            .ReturnsAsync(user);

        var request = new LoginRequest
        {
            Email = user.Email,
            Password = "WrongPassword@123"
        };

        // Act + Assert
        await Assert.ThrowsAsync<UnauthorizedAccessException>(
            () => _authService.LoginAsync(request));
    }

    private static User CreateUserWithPassword(string email, string password, string designation)
    {
        var user = new User
        {
            UserId = 25,
            Name = "Test User",
            DOB = new DateTime(2000, 1, 1),
            Designation = designation,
            Email = email
        };

        user.PasswordHash = new PasswordHasher<User>()
            .HashPassword(user, password);

        return user;
    }

    private static IConfiguration CreateConfiguration()
    {
        var testKey = Convert.ToBase64String(
            Enumerable.Range(1, 64).Select(value => (byte)value).ToArray());

        var settings = new Dictionary<string, string?>
        {
            ["Jwt:Key"] = testKey,
            ["Jwt:Issuer"] = "StudentRecords.API.Tests",
            ["Jwt:Audience"] = "StudentRecords.Tests",
            ["Jwt:ExpiryMinutes"] = "60"
        };

        return new ConfigurationBuilder()
            .AddInMemoryCollection(settings)
            .Build();
    }
}
