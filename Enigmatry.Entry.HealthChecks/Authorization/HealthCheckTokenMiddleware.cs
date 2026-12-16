using System.Security.Cryptography;
using System.Text;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Logging;

namespace Enigmatry.Entry.HealthChecks.Authorization;

// Checks the token itself rather than through an authorization policy, so it neither depends on the host's
// authentication setup nor can be bypassed by AllowAnonymous metadata on an enclosing route group.
internal sealed class HealthCheckTokenMiddleware
{
    private readonly RequestDelegate _next;
    private readonly byte[] _requiredTokenHash;
    private readonly ILogger<HealthCheckTokenMiddleware> _logger;

    public HealthCheckTokenMiddleware(RequestDelegate next, string requiredToken, ILogger<HealthCheckTokenMiddleware> logger)
    {
        _next = next;
        _requiredTokenHash = Hash(requiredToken);
        _logger = logger;
    }

    public async Task InvokeAsync(HttpContext context)
    {
        if (CryptographicOperations.FixedTimeEquals(Hash(context.Request.Query["token"].ToString()), _requiredTokenHash))
        {
            await _next(context);
            return;
        }

        _logger.LogWarning("Health check request rejected: missing or invalid token");
        context.Response.StatusCode = StatusCodes.Status401Unauthorized;
    }

    private static byte[] Hash(string token) => SHA256.HashData(Encoding.UTF8.GetBytes(token));
}
