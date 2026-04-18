using System.Text;
using Serilog;
using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.IdentityModel.Tokens;
using Asp.Versioning;
using Syndic.Infrastructure;
using Syndic.API.Middleware;
using Microsoft.AspNetCore.RateLimiting;
using System.Threading.RateLimiting;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();
builder.Services.AddHealthChecks();
builder.Services.AddOutputCache(); // Caching heavily accessed endpoints

// Enable API Versioning for backwards compatibility
builder.Services.AddApiVersioning(options =>
{
    options.DefaultApiVersion = new ApiVersion(1, 0);
    options.AssumeDefaultVersionWhenUnspecified = true;
    options.ReportApiVersions = true;
});

// Configure Infrastructure and Dependency Injection
var connectionString = builder.Configuration.GetConnectionString("DefaultConnection") 
    ?? "Server=(localdb)\\mssqllocaldb;Database=SyndicPlatformDb;Trusted_Connection=True;MultipleActiveResultSets=true";

builder.Services.AddInfrastructure(connectionString);

// Add JWT Authentication
var tokenKey = builder.Configuration.GetSection("AppSettings:Token").Value ?? "super-secret-key-that-needs-to-be-long-enough";
builder.Services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
    .AddJwtBearer(options =>
    {
        options.TokenValidationParameters = new TokenValidationParameters
        {
            ValidateIssuerSigningKey = true,
            IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(tokenKey)),
            ValidateIssuer = false,
            ValidateAudience = false
        };
    });

Stripe.StripeConfiguration.ApiKey = builder.Configuration.GetSection("Stripe:SecretKey").Value ?? "sk_test_dummy";

// Configure Rate Limiter
builder.Services.AddRateLimiter(options =>
{
    options.GlobalLimiter = PartitionedRateLimiter.Create<HttpContext, string>(httpContext =>
        RateLimitPartition.GetFixedWindowLimiter(
            partitionKey: httpContext.User.Identity?.Name ?? httpContext.Request.Headers.Host.ToString(),
            factory: partition => new FixedWindowRateLimiterOptions
            {
                AutoReplenishment = true,
                PermitLimit = 100, // Maximum of 100 requests
                QueueLimit = 2,
                Window = TimeSpan.FromMinutes(1) // per 1 minute window
            }));
    options.RejectionStatusCode = StatusCodes.Status429TooManyRequests;
});

// Configure Serilog for structured logging compatible with Render Dashboard
Log.Logger = new LoggerConfiguration()
    .MinimumLevel.Information()
    .WriteTo.Console(outputTemplate: "[{Timestamp:HH:mm:ss} {Level:u3}] {Message:lj}{NewLine}{Exception}")
    .CreateLogger();

builder.Host.UseSerilog();

var app = builder.Build();

// Configure the HTTP request pipeline.
app.UseMiddleware<GlobalExceptionMiddleware>();
app.UseMiddleware<RequestLoggingMiddleware>();

// Enable Caching on Middleware pipeline natively
app.UseOutputCache();

// Enable Swagger on all environments (Render uses HTTPS at edge, not in container)
app.UseSwagger();
app.UseSwaggerUI();

// Health check endpoint (required by Dockerfile HEALTHCHECK)
app.MapHealthChecks("/health");

app.UseRateLimiter(); // Enable configured Rate Limiting securely

app.UseAuthentication();
app.UseAuthorization();

app.MapControllers();

app.Run();
