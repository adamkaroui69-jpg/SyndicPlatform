namespace Syndic.Domain.Interfaces;

public interface INotificationService
{
    Task SendPushNotificationAsync(string fcmToken, string title, string body, string type);
    Task SendMulticastPushNotificationAsync(IEnumerable<string> fcmTokens, string title, string body, string type);
}
