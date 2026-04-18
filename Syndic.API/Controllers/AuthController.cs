using System.Security.Claims;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;
using Syndic.Domain.Entities;
using Syndic.Domain.Interfaces;
using Syndic.Shared.DTOs;

namespace Syndic.API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class AuthController : ControllerBase
{
    private readonly IAuthService _authService;
    private readonly IRepository<ApplicationUser> _userRepository;

    public AuthController(IAuthService authService, IRepository<ApplicationUser> userRepository)
    {
        _authService = authService;
        _userRepository = userRepository;
    }

    [HttpPost("login")]
    public async Task<IActionResult> Login([FromBody] LoginDto loginDto)
    {
        var users = await _userRepository.GetAllAsync();
        var user = users.FirstOrDefault(u => u.Email.ToLower() == loginDto.Email.ToLower());

        if (user == null)
            return Unauthorized("Invalid email or password");

        if (!_authService.VerifyPasswordHash(loginDto.Password, user.PasswordHash, user.PasswordSalt))
            return Unauthorized("Invalid email or password");

        var token = _authService.CreateToken(user);
        var refreshToken = _authService.GenerateRefreshToken();
        
        user.RefreshToken = refreshToken;
        user.RefreshTokenExpiryTime = DateTime.UtcNow.AddDays(7);
        await _userRepository.UpdateAsync(user);

        return Ok(new TokenModel { AccessToken = token, RefreshToken = refreshToken });
    }

    [HttpPost("register")]
    public async Task<IActionResult> Register([FromBody] RegisterDto registerDto)
    {
        var users = await _userRepository.GetAllAsync();
        if (users.Any(u => u.Email.ToLower() == registerDto.Email.ToLower()))
            return BadRequest("Email already exists");

        _authService.CreatePasswordHash(registerDto.Password, out string passwordHash, out byte[] passwordSalt);

        var newUser = new ApplicationUser
        {
            FirstName = registerDto.FirstName,
            LastName = registerDto.LastName,
            Email = registerDto.Email,
            PhoneNumber = registerDto.PhoneNumber,
            Block = registerDto.Block,
            ApartmentNumber = registerDto.ApartmentNumber,
            PasswordHash = passwordHash,
            PasswordSalt = passwordSalt,
            Role = "Resident" // Default role
        };

        await _userRepository.AddAsync(newUser);

        return StatusCode(201, "User created successfully");
    }

    [HttpPost("refresh-token")]
    public async Task<IActionResult> RefreshToken([FromBody] TokenModel tokenModel)
    {
        if (tokenModel is null)
            return BadRequest("Invalid client request");

        string accessToken = tokenModel.AccessToken;
        string refreshToken = tokenModel.RefreshToken;

        var principal = _authService.GetPrincipalFromExpiredToken(accessToken);
        if (principal == null)
            return BadRequest("Invalid access token or refresh token");

        var userIdClaim = principal.FindFirst(ClaimTypes.NameIdentifier);
        if (userIdClaim == null || !int.TryParse(userIdClaim.Value, out int userId))
            return BadRequest("Invalid access token");

        var user = await _userRepository.GetByIdAsync(userId);
        if (user == null || user.RefreshToken != refreshToken || user.RefreshTokenExpiryTime <= DateTime.UtcNow)
            return BadRequest("Invalid access token or refresh token");

        var newAccessToken = _authService.CreateToken(user);
        var newRefreshToken = _authService.GenerateRefreshToken();

        user.RefreshToken = newRefreshToken;
        // Optionally update the refresh token expiry time
        // user.RefreshTokenExpiryTime = DateTime.UtcNow.AddDays(7);
        await _userRepository.UpdateAsync(user);

        return Ok(new TokenModel
        {
            AccessToken = newAccessToken,
            RefreshToken = newRefreshToken
        });
    }

    [Authorize]
    [HttpPost("register-fcm-token")]
    public async Task<IActionResult> RegisterFcmToken([FromBody] FcmTokenDto tokenDto)
    {
        var userIdClaim = User.FindFirst(ClaimTypes.NameIdentifier);
        if (userIdClaim == null || !int.TryParse(userIdClaim.Value, out int userId))
            return Unauthorized("Invalid user token");

        var user = await _userRepository.GetByIdAsync(userId);
        if (user == null)
            return NotFound("User not found");

        user.FcmToken = tokenDto.FcmToken;
        await _userRepository.UpdateAsync(user);

        return Ok("FCM token successfully registered and mapped securely.");
    }
}
