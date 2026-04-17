using FirebaseAdmin;
using FirebaseAdmin.Messaging;
using Google.Apis.Auth.OAuth2;
using Syndic.Domain.Interfaces;

namespace Syndic.Infrastructure.Services;

public class FirebaseNotificationService : INotificationService
{
    public FirebaseNotificationService()
    {
        if (FirebaseApp.DefaultInstance == null)
        {
            // Requires GOOGLE_APPLICATION_CREDENTIALS environment variable
            // or initialize with specific credential file in production.
            try 
            {
                FirebaseApp.Create(new AppOptions
                {
                    Credential = GoogleCredential.GetApplicationDefault() 
                });
            }
            catch (Exception)
            {
                // Fallback for development if credentials aren't set yet
            }
        }
    }

    public async Task SendPushNotificationAsync(string fcmToken, string title, string body, string type)
    {
        if (FirebaseApp.DefaultInstance == null) return;

        var message = new Message()
        {
            Token = fcmToken,
            Notification = new Notification
            {
                Title = title,
                Body = body
            },
            Data = new Dictionary<string, string>
            {
                { "type", type }
            }
        };

        await FirebaseMessaging.DefaultInstance.SendAsync(message);
    }

    public async Task SendMulticastPushNotificationAsync(IEnumerable<string> fcmTokens, string title, string body, string type)
    {
        if (FirebaseApp.DefaultInstance == null || !fcmTokens.Any()) return;

        var message = new MulticastMessage()
        {
            Tokens = fcmTokens.ToList(),
            Notification = new Notification
            {
                Title = title,
                Body = body
            },
            Data = new Dictionary<string, string>
            {
                { "type", type }
            }
        };

        await FirebaseMessaging.DefaultInstance.SendEachForMulticastAsync(message);
    }
}
