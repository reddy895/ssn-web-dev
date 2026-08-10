namespace SSNEmployeeRequestPortal.Services;

public class JwtTokenMiddleware
{
    private readonly RequestDelegate _next;

    public JwtTokenMiddleware(RequestDelegate next)
    {
        _next = next;
    }

    public async Task InvokeAsync(HttpContext context, JwtService jwtService)
    {
        string? token = null;

        // 1. Check Authorization header: Bearer <token>
        if (context.Request.Headers.TryGetValue("Authorization", out var authHeader))
        {
            var authHeaderStr = authHeader.ToString();
            if (authHeaderStr.StartsWith("Bearer ", StringComparison.OrdinalIgnoreCase))
            {
                token = authHeaderStr["Bearer ".Length..].Trim();
            }
        }

        // 2. Check Cookie if header absent: jwt_token
        if (string.IsNullOrWhiteSpace(token) && context.Request.Cookies.TryGetValue("jwt_token", out var cookieToken))
        {
            token = cookieToken;
        }

        // 3. Validate Token & Attach User to HttpContext
        if (!string.IsNullOrWhiteSpace(token))
        {
            if (jwtService.ValidateToken(token, out var principal) && principal != null)
            {
                context.User = principal;
            }
        }

        await _next(context);
    }
}
