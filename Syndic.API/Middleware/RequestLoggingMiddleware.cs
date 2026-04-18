using System.Diagnostics;
using Serilog;

namespace Syndic.API.Middleware;

public class RequestLoggingMiddleware
{
    private readonly RequestDelegate _next;

    public RequestLoggingMiddleware(RequestDelegate next)
    {
        _next = next;
    }

    public async Task InvokeAsync(HttpContext context)
    {
        var sw = Stopwatch.StartNew();
        
        try
        {
            await _next(context);
        }
        finally
        {
            sw.Stop();
            var statusCode = context.Response.StatusCode;

            // Log format structured securely for Render Dashboard processing
            if (statusCode >= 500)
            {
                Log.Error("SERVER EXCEPTION [{StatusCode}] {Method} {Path} - Processing Time: {ElapsedMs}ms",
                    statusCode, context.Request.Method, context.Request.Path, sw.ElapsedMilliseconds);
            }
            else if (statusCode == 400 || statusCode == 401 || statusCode == 403)
            {
                if (context.Request.Path.StartsWithSegments("/api/auth"))
                {
                    Log.Warning("AUTH/SECURITY FAILURE [{StatusCode}] {Method} {Path} - Potential unauthorized access detected. Processing Time: {ElapsedMs}ms",
                        statusCode, context.Request.Method, context.Request.Path, sw.ElapsedMilliseconds);
                }
                else if (context.Request.Path.StartsWithSegments("/api/payments"))
                {
                    Log.Warning("PAYMENT TRANSACTION FAILURE [{StatusCode}] {Method} {Path} - Payment validation failed. Processing Time: {ElapsedMs}ms",
                        statusCode, context.Request.Method, context.Request.Path, sw.ElapsedMilliseconds);
                }
                else
                {
                    Log.Warning("CLIENT ERROR [{StatusCode}] {Method} {Path} - Processing Time: {ElapsedMs}ms",
                        statusCode, context.Request.Method, context.Request.Path, sw.ElapsedMilliseconds);
                }
            }
            else
            {
                Log.Information("SUCCESS [{StatusCode}] {Method} {Path} - Processing Time: {ElapsedMs}ms",
                    statusCode, context.Request.Method, context.Request.Path, sw.ElapsedMilliseconds);
            }
        }
    }
}
