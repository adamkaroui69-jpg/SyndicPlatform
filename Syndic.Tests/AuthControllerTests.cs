using Microsoft.AspNetCore.Mvc;
using Moq;
using Syndic.API.Controllers;
using Syndic.Domain.Entities;
using Syndic.Domain.Interfaces;
using Syndic.Shared.DTOs;
using Xunit;

namespace Syndic.Tests;

public class AuthControllerTests
{
    private readonly Mock<IAuthService> _authServiceMock;
    private readonly Mock<IRepository<ApplicationUser>> _userRepoMock;
    private readonly AuthController _controller;

    public AuthControllerTests()
    {
        _authServiceMock = new Mock<IAuthService>();
        _userRepoMock = new Mock<IRepository<ApplicationUser>>();
        _controller = new AuthController(_authServiceMock.Object, _userRepoMock.Object);
    }

    [Fact]
    public async Task Register_WithExistingEmail_ReturnsBadRequest()
    {
        // Arrange
        var existingEmail = "test@example.com";
        var users = new List<ApplicationUser> { new ApplicationUser { Email = existingEmail } };

        _userRepoMock.Setup(repo => repo.GetAllAsync()).ReturnsAsync(users);

        var registerDto = new RegisterDto
        {
            Email = existingEmail,
            Password = "Password123!",
            FirstName = "John",
            LastName = "Doe"
        };

        // Act
        var result = await _controller.Register(registerDto);

        // Assert
        var badRequestResult = Assert.IsType<BadRequestObjectResult>(result);
        Assert.Equal("Email already exists", badRequestResult.Value);
    }

    [Fact]
    public async Task Register_WithValidData_ReturnsStatusCode201()
    {
        // Arrange
        _userRepoMock.Setup(repo => repo.GetAllAsync()).ReturnsAsync(new List<ApplicationUser>());
        
        string passHash = "hash";
        byte[] passSalt = new byte[] { 1, 2, 3 };
        
        _authServiceMock
            .Setup(s => s.CreatePasswordHash(It.IsAny<string>(), out passHash, out passSalt));

        var registerDto = new RegisterDto
        {
            Email = "new@example.com",
            Password = "SecurePassword!",
            FirstName = "Alice",
            LastName = "Smith"
        };

        // Act
        var result = await _controller.Register(registerDto);

        // Assert
        var objectResult = Assert.IsType<ObjectResult>(result);
        Assert.Equal(201, objectResult.StatusCode);
        _userRepoMock.Verify(repo => repo.AddAsync(It.IsAny<ApplicationUser>()), Times.Once);
    }

    [Fact]
    public async Task Login_WithInvalidCredentials_ReturnsUnauthorized()
    {
        // Arrange
        _userRepoMock.Setup(repo => repo.GetAllAsync()).ReturnsAsync(new List<ApplicationUser>());

        var loginDto = new LoginDto
        {
            Email = "nonexistent@example.com",
            Password = "password"
        };

        // Act
        var result = await _controller.Login(loginDto);

        // Assert
        Assert.IsType<UnauthorizedObjectResult>(result);
    }

    [Fact]
    public async Task Login_WithValidCredentials_ReturnsTokens()
    {
        // Arrange
        var user = new ApplicationUser 
        { 
            Id = 1, 
            Email = "user@example.com", 
            PasswordHash = "hash", 
            PasswordSalt = new byte[0] 
        };
        _userRepoMock.Setup(repo => repo.GetAllAsync()).ReturnsAsync(new List<ApplicationUser> { user });
        
        _authServiceMock.Setup(s => s.VerifyPasswordHash(It.IsAny<string>(), It.IsAny<string>(), It.IsAny<byte[]>())).Returns(true);
        _authServiceMock.Setup(s => s.CreateToken(user)).Returns("mock-access-token");
        _authServiceMock.Setup(s => s.GenerateRefreshToken()).Returns("mock-refresh-token");

        var loginDto = new LoginDto { Email = "user@example.com", Password = "password" };

        // Act
        var result = await _controller.Login(loginDto);

        // Assert
        var okResult = Assert.IsType<OkObjectResult>(result);
        var tokenModel = Assert.IsType<TokenModel>(okResult.Value);
        Assert.Equal("mock-access-token", tokenModel.AccessToken);
        Assert.Equal("mock-refresh-token", tokenModel.RefreshToken);
    }
}
