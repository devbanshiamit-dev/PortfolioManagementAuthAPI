using PortfolioManagementAuthAPI.DTO;
using PortfolioManagementAuthAPI.Services;
using System.Net;

namespace PortfolioManagementAuthAPI.Middleware;

public class AuthenticationMiddleware
{
    private readonly RequestDelegate _next;

    public AuthenticationMiddleware(RequestDelegate next)
    {
        _next = next;
    }

    public async Task InvokeAsync(
        HttpContext context,
        IJwtMethods jwt)
    {

        var path = context.Request.Path.Value;
        Console.WriteLine($"REQUEST PATH: {path}");

        if (path?.Equals("/api/auth/login", StringComparison.OrdinalIgnoreCase) == true ||
            path?.Equals("/api/auth/register", StringComparison.OrdinalIgnoreCase) == true ||
            path?.Equals("/api/new/register", StringComparison.OrdinalIgnoreCase) == true||
            path?.Equals("/api/new/login", StringComparison.OrdinalIgnoreCase) == true)
        {
            await _next(context);
            return;
        }

        var authHeader = context.Request.Headers.Authorization.ToString();

        if (string.IsNullOrWhiteSpace(authHeader))
        {
            await UnauthorizedResponse(context, "Authorization header is missing.");
            return;
        }

        if (!authHeader.StartsWith("Bearer "))
        {
            await UnauthorizedResponse(context, "Invalid authorization scheme.");
            return;
        }

        var token = authHeader["Bearer ".Length..].Trim();

        var principal = jwt.ValidateToken(token);

        if (principal is null)
        {
            await UnauthorizedResponse(context, "Invalid or expired token.");
            return;
        }

        context.User = principal;

        await _next(context);
    }

    private static async Task UnauthorizedResponse(
        HttpContext context,
        string message)
    {
        context.Response.StatusCode = (int)HttpStatusCode.Unauthorized;

        await context.Response.WriteAsJsonAsync(
            new AuthResponse
            {
                StatusCode = 401,
                Message = message
            });
    }
}