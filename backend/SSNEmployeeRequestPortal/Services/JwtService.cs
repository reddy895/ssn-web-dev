using Microsoft.Extensions.Options;
using System.Security.Claims;
using System.Security.Cryptography;
using System.Text;
using System.Text.Json;

namespace SSNEmployeeRequestPortal.Services;

public class JwtService
{
    private readonly JwtOptions _options;
    private readonly ILogger<JwtService> _logger;

    public JwtService(IOptions<JwtOptions> options, ILogger<JwtService> logger)
    {
        _options = options.Value;
        _logger = logger;
    }

    public string GenerateToken(string userId, string userName, string role, string? mobile = null, string? email = null, string? department = null)
    {
        var header = new Dictionary<string, object>
        {
            { "alg", "HS256" },
            { "typ", "JWT" }
        };

        var now = DateTimeOffset.UtcNow;
        var expires = now.AddMinutes(_options.ExpirationMinutes > 0 ? _options.ExpirationMinutes : 1440);

        var payload = new Dictionary<string, object>
        {
            { "sub", userId },
            { "name", userName },
            { "role", role },
            { "iss", _options.Issuer },
            { "aud", _options.Audience },
            { "iat", now.ToUnixTimeSeconds() },
            { "exp", expires.ToUnixTimeSeconds() }
        };

        if (!string.IsNullOrWhiteSpace(mobile)) payload["mobile"] = mobile;
        if (!string.IsNullOrWhiteSpace(email)) payload["email"] = email;
        if (!string.IsNullOrWhiteSpace(department)) payload["dept"] = department;

        var headerJson = JsonSerializer.Serialize(header);
        var payloadJson = JsonSerializer.Serialize(payload);

        var headerBase64 = Base64UrlEncode(Encoding.UTF8.GetBytes(headerJson));
        var payloadBase64 = Base64UrlEncode(Encoding.UTF8.GetBytes(payloadJson));

        var unsignedToken = $"{headerBase64}.{payloadBase64}";
        var signatureBase64 = ComputeHmacSha256(unsignedToken, _options.SecretKey);

        var token = $"{unsignedToken}.{signatureBase64}";
        _logger.LogInformation("JWT Token generated for User: {UserId}, Role: {Role}, Expires: {Exp}", userId, role, expires);
        return token;
    }

    public bool ValidateToken(string token, out ClaimsPrincipal? principal)
    {
        principal = null;
        if (string.IsNullOrWhiteSpace(token)) return false;

        var parts = token.Trim().Split('.');
        if (parts.Length != 3) return false;

        var headerBase64 = parts[0];
        var payloadBase64 = parts[1];
        var signatureBase64 = parts[2];

        // 1. Verify HMACSHA256 signature
        var unsignedToken = $"{headerBase64}.{payloadBase64}";
        var expectedSignature = ComputeHmacSha256(unsignedToken, _options.SecretKey);

        if (!CryptographicOperations.FixedTimeEquals(
                Encoding.UTF8.GetBytes(signatureBase64),
                Encoding.UTF8.GetBytes(expectedSignature)))
        {
            _logger.LogWarning("JWT Token signature validation failed.");
            return false;
        }

        try
        {
            // 2. Decode Payload
            var payloadBytes = Base64UrlDecode(payloadBase64);
            var payloadJson = Encoding.UTF8.GetString(payloadBytes);
            using var doc = JsonDocument.Parse(payloadJson);
            var root = doc.RootElement;

            // 3. Check expiration
            if (root.TryGetProperty("exp", out var expElement))
            {
                var expSeconds = expElement.GetInt64();
                var expTime = DateTimeOffset.FromUnixTimeSeconds(expSeconds);
                if (DateTimeOffset.UtcNow > expTime)
                {
                    _logger.LogWarning("JWT Token has expired.");
                    return false;
                }
            }

            // 4. Build ClaimsPrincipal
            var claims = new List<Claim>();
            if (root.TryGetProperty("sub", out var sub)) claims.Add(new Claim(ClaimTypes.NameIdentifier, sub.GetString() ?? ""));
            if (root.TryGetProperty("name", out var name)) claims.Add(new Claim(ClaimTypes.Name, name.GetString() ?? ""));
            if (root.TryGetProperty("role", out var role)) claims.Add(new Claim(ClaimTypes.Role, role.GetString() ?? ""));
            if (root.TryGetProperty("mobile", out var mobile)) claims.Add(new Claim("Mobile", mobile.GetString() ?? ""));
            if (root.TryGetProperty("email", out var email)) claims.Add(new Claim(ClaimTypes.Email, email.GetString() ?? ""));
            if (root.TryGetProperty("dept", out var dept)) claims.Add(new Claim("Department", dept.GetString() ?? ""));

            var identity = new ClaimsIdentity(claims, "JwtBearer");
            principal = new ClaimsPrincipal(identity);
            return true;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error decoding JWT token payload.");
            return false;
        }
    }

    private static string ComputeHmacSha256(string data, string secret)
    {
        using var hmac = new HMACSHA256(Encoding.UTF8.GetBytes(secret));
        var hash = hmac.ComputeHash(Encoding.UTF8.GetBytes(data));
        return Base64UrlEncode(hash);
    }

    private static string Base64UrlEncode(byte[] input)
    {
        return Convert.ToBase64String(input)
            .TrimEnd('=')
            .Replace('+', '-')
            .Replace('/', '_');
    }

    private static byte[] Base64UrlDecode(string input)
    {
        var base64 = input.Replace('-', '+').Replace('_', '/');
        switch (base64.Length % 4)
        {
            case 2: base64 += "=="; break;
            case 3: base64 += "="; break;
        }
        return Convert.FromBase64String(base64);
    }
}
