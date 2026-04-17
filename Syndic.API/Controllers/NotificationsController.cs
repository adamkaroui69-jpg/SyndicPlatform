using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Syndic.Domain.Entities;
using Syndic.Domain.Interfaces;
using Syndic.Shared.DTOs;
using System.Security.Claims;

namespace Syndic.API.Controllers;

[Authorize]
[ApiController]
[Route("api/[controller]")]
public class NotificationsController : ControllerBase
{
    private readonly IRepository<Notification> _notificationRepository;
    private readonly IRepository<ApplicationUser> _userRepository;
    private readonly INotificationService _notificationService;

    public NotificationsController(
        IRepository<Notification> notificationRepository,
        IRepository<ApplicationUser> userRepository,
        INotificationService notificationService)
    {
        _notificationRepository = notificationRepository;
        _userRepository = userRepository;
        _notificationService = notificationService;
    }

    [HttpGet]
    public async Task<IActionResult> GetMyNotifications()
    {
        var userIdString = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
        if (!int.TryParse(userIdString, out int userId))
            return Unauthorized();

        var notifications = await _notificationRepository.GetAllAsync();
        var myNotifications = notifications.Where(n => n.UserId == userId || n.UserId == null)
            .OrderByDescending(n => n.CreatedAt)
            .ToList();

        return Ok(myNotifications);
    }

    [Authorize(Roles = "Admin")]
    [HttpPost("send")]
    public async Task<IActionResult> SendNotification([FromBody] SendNotificationRequest request)
    {
        var allUsers = await _userRepository.GetAllAsync();
        var targetUsers = allUsers.AsEnumerable();

        if (!request.ToAllResidents)
        {
            if (!string.IsNullOrEmpty(request.TargetBlock))
            {
                targetUsers = targetUsers.Where(u => u.Block.Equals(request.TargetBlock, StringComparison.OrdinalIgnoreCase));
            }
            if (!string.IsNullOrEmpty(request.TargetApartmentNumber))
            {
                targetUsers = targetUsers.Where(u => u.ApartmentNumber.Equals(request.TargetApartmentNumber, StringComparison.OrdinalIgnoreCase));
            }
        }

        var fcmTokens = new List<string>();

        foreach (var user in targetUsers)
        {
            // Store locally in database for history
            var notificationRecord = new Notification
            {
                Title = request.Title,
                Message = request.Body,
                Type = request.Type,
                IsRead = false,
                CreatedAt = DateTime.UtcNow,
                UserId = user.Id
            };
            await _notificationRepository.AddAsync(notificationRecord);

            // Collect FCM token
            if (!string.IsNullOrEmpty(user.FcmToken))
            {
                fcmTokens.Add(user.FcmToken);
            }
        }

        // Send Push Notifications explicitly using Firebase if tokens exist
        if (fcmTokens.Any())
        {
            await _notificationService.SendMulticastPushNotificationAsync(fcmTokens, request.Title, request.Body, request.Type);
        }

        return Ok(new { Message = $"Notification dispatched to {targetUsers.Count()} users." });
    }
}
