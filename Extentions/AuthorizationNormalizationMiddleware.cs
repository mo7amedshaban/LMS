using System.Threading.Tasks;
using Microsoft.AspNetCore.Http;

namespace my_api.Extentions;

public class AuthorizationNormalizationMiddleware
{
    private readonly RequestDelegate _next;

    public AuthorizationNormalizationMiddleware(RequestDelegate next)
    {
        _next = next;
    }

    public async Task InvokeAsync(HttpContext context)
    {
        if (context.Request.Headers.TryGetValue("Authorization", out var headerValues))
        {
            var header = headerValues.ToString();
            if (!string.IsNullOrWhiteSpace(header))
            {
                // If user pasted token without Bearer prefix, add it.
                if (!header.StartsWith("Bearer ", System.StringComparison.OrdinalIgnoreCase))
                {
                    // If header already looks like a raw token (no spaces), prefix with Bearer
                    if (!header.Contains(" "))
                    {
                        context.Request.Headers["Authorization"] = "Bearer " + header;
                    }
                }
                else
                {
                    // Normalize double Bearer case: "Bearer Bearer <token>"
                    var parts = header.Split(' ', 3);
                    if (parts.Length >= 2 && parts[0].Equals("Bearer", System.StringComparison.OrdinalIgnoreCase) && parts[1].Equals("Bearer", System.StringComparison.OrdinalIgnoreCase) && parts.Length == 3)
                    {
                        context.Request.Headers["Authorization"] = "Bearer " + parts[2];
                    }
                }
            }
        }

        await _next(context);
    }
}

