using Microsoft.EntityFrameworkCore;
using Npgsql.EntityFrameworkCore.PostgreSQL;
using Microsoft.Extensions.DependencyInjection;
using Syndic.Domain.Interfaces;
using Syndic.Infrastructure.Data;
using Syndic.Infrastructure.Repositories;
using Syndic.Infrastructure.Services;

namespace Syndic.Infrastructure;

public static class DependencyInjection
{
    public static IServiceCollection AddInfrastructure(this IServiceCollection services, string connectionString)
    {
        services.AddDbContext<ApplicationDbContext>(options =>
            options.UseNpgsql(connectionString));

        // Add repository registrations here
        services.AddScoped(typeof(IRepository<>), typeof(Repository<>));
        services.AddScoped<IAuthService, AuthService>();
        services.AddSingleton<INotificationService, FirebaseNotificationService>();

        return services;
    }
}
