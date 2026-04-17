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
public class NewsController : ControllerBase
{
    private readonly IRepository<NewsItem> _newsRepository;
    private readonly IRepository<NewsLike> _newsLikeRepository;
    private readonly IRepository<ApplicationUser> _userRepository;
    private readonly IRepository<Notification> _notificationRepository;
    private readonly INotificationService _notificationService;

    public NewsController(
        IRepository<NewsItem> newsRepository,
        IRepository<NewsLike> newsLikeRepository,
        IRepository<ApplicationUser> userRepository,
        IRepository<Notification> notificationRepository,
        INotificationService notificationService)
    {
        _newsRepository = newsRepository;
        _newsLikeRepository = newsLikeRepository;
        _userRepository = userRepository;
        _notificationRepository = notificationRepository;
        _notificationService = notificationService;
    }

    [HttpGet]
    public async Task<IActionResult> GetNews()
    {
        var news = await _newsRepository.GetAllAsync();
        var likes = await _newsLikeRepository.GetAllAsync();

        var newsResponse = news.OrderByDescending(n => n.PublishedDate).Select(n => new
        {
            n.Id,
            n.Title,
            n.Content,
            n.ImageUrl,
            n.PublishedDate,
            LikesCount = likes.Count(l => l.NewsItemId == n.Id)
        });

        return Ok(newsResponse);
    }

    [Authorize(Roles = "Admin")]
    [HttpPost]
    public async Task<IActionResult> AddNews([FromBody] CreateNewsRequest request)
    {
        var newsItem = new NewsItem
        {
            Title = request.Title,
            Content = request.Content,
            ImageUrl = request.ImageUrl,
            PublishedDate = DateTime.UtcNow
        };

        await _newsRepository.AddAsync(newsItem);

        // Notify residents
        var users = await _userRepository.GetAllAsync();
        var fcmTokens = new List<string>();

        foreach (var user in users)
        {
            var notificationRecord = new Notification
            {
                Title = "New Announcement!",
                Message = request.Title,
                Type = "NewResidenceNews",
                IsRead = false,
                CreatedAt = DateTime.UtcNow,
                UserId = user.Id
            };
            await _notificationRepository.AddAsync(notificationRecord);

            if (!string.IsNullOrEmpty(user.FcmToken))
                fcmTokens.Add(user.FcmToken);
        }

        if (fcmTokens.Any())
        {
            await _notificationService.SendMulticastPushNotificationAsync(fcmTokens, "New Announcement!", request.Title, "NewResidenceNews");
        }

        return CreatedAtAction(nameof(GetNews), new { id = newsItem.Id }, newsItem);
    }

    [HttpPost("{id}/like")]
    public async Task<IActionResult> LikeNews(int id)
    {
        var userIdString = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
        if (!int.TryParse(userIdString, out int userId))
            return Unauthorized();

        var likes = await _newsLikeRepository.GetAllAsync();
        
        if (likes.Any(l => l.NewsItemId == id && l.UserId == userId))
            return BadRequest("Already liked");

        var newLike = new NewsLike
        {
            NewsItemId = id,
            UserId = userId
        };

        await _newsLikeRepository.AddAsync(newLike);

        return Ok();
    }
}
