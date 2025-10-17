using System.Security.Claims;
using System.Security.Cryptography;
using System.Text;
using System.Text.Json;

namespace Application.Common;

public static class TokenGenerator
{
    private const string secret = "jB2nPqj4Eo6S9uM4kC5IHzxwY8R53dfwF5ZQf7k7oOE=";
    private static string Base64UrlEncode(byte[] input)
    {
        string s = Convert.ToBase64String(input);
        s = s.Split('=')[0];
        s = s.Replace('+', '-').Replace('/', '_');
        return s;
    }

    private static byte[] Base64UrlDecodeBytes(string input)
    {
        var s = input.Replace('-', '+').Replace('_', '/');
        switch (s.Length % 4)
        {
            case 2: s += "=="; break;
            case 3: s += "="; break;
            case 0: break;
            default: throw new FormatException("Invalid base64url string!");
        }
        return Convert.FromBase64String(s);
    }
    
    private static byte[] SignHMACSHA256(byte[] key, byte[] data)
    {
        using var hmac = new HMACSHA256(key);
        return hmac.ComputeHash(data);
    }
    
    public static string CreateToken(
        IDictionary<string, object> claims,
        string issuer = "userManagement",
        string audience = "userManagement",
        int lifetimeSeconds = 900 
    )
    {
        var secretBytes = Convert.FromBase64String(secret);
        
        if (secretBytes == null || secretBytes.Length < 16)
            throw new ArgumentException("Secret is null or too short. Use at least 16 bytes (preferably 32+).");
        
        var header = new Dictionary<string, object>
        {
            ["alg"] = "HS256",
            ["typ"] = "JWT"
        };
        var headerJson = JsonSerializer.Serialize(header);
        byte[] headerBytes = Encoding.UTF8.GetBytes(headerJson);
        var headerEncoded = Base64UrlEncode(headerBytes);
        
        var payload = new Dictionary<string, object>(claims ?? new Dictionary<string, object>());

        var now = DateTimeOffset.UtcNow.ToUnixTimeSeconds();
        payload["iat"] = now;
        payload["exp"] = now + lifetimeSeconds;
        if (!string.IsNullOrEmpty(issuer)) payload["iss"] = issuer;
        if (!string.IsNullOrEmpty(audience)) payload["aud"] = audience;

        var payloadJson = JsonSerializer.Serialize(payload);
        var payloadBytes = Encoding.UTF8.GetBytes(payloadJson);
        var payloadEncoded = Base64UrlEncode(payloadBytes);

        var unsignedToken = $"{headerEncoded}.{payloadEncoded}";
        var signature = SignHMACSHA256(secretBytes, Encoding.UTF8.GetBytes(unsignedToken));
        var signatureEncoded = Base64UrlEncode(signature);

        return $"{unsignedToken}.{signatureEncoded}";
    }
    
    public class ValidateResult
    {
        public bool IsValid { get; init; }
        public string Error { get; init; }
        public IDictionary<string, object> Payload { get; init; }
        public ClaimsPrincipal Principal { get; init; }
    }
    
    public static ValidateResult ValidateToken(
        string token,
        string expectedIssuer = null,
        string expectedAudience = null,
        long clockSkewSeconds = 60 
    )
    {
        var secretBytes = Convert.FromBase64String(secret);
        
        try
        {
            if (string.IsNullOrWhiteSpace(token))
                return new ValidateResult { IsValid = false, Error = "Token is empty" };

            var parts = token.Split('.');
            if (parts.Length != 3)
                return new ValidateResult { IsValid = false, Error = "Token must have 3 parts" };

            var headerBytes = Base64UrlDecodeBytes(parts[0]);
            var payloadBytes = Base64UrlDecodeBytes(parts[1]);
            var signatureBytes = Base64UrlDecodeBytes(parts[2]);

            var unsigned = $"{parts[0]}.{parts[1]}";
            var expectedSig = SignHMACSHA256(secretBytes, Encoding.UTF8.GetBytes(unsigned));
            
            if (!CryptographicOperations.FixedTimeEquals(expectedSig, signatureBytes))
                return new ValidateResult { IsValid = false, Error = "Invalid signature" };
            
            var payloadJson = Encoding.UTF8.GetString(payloadBytes);
            var doc = JsonDocument.Parse(payloadJson);
            var root = doc.RootElement;
            
            var now = DateTimeOffset.UtcNow.ToUnixTimeSeconds();
            if (root.TryGetProperty("exp", out var expEl))
            {
                var exp = expEl.GetInt64();
                if (now - clockSkewSeconds > exp)
                    return new ValidateResult { IsValid = false, Error = "Token expired" };
            }
            
            if (root.TryGetProperty("nbf", out var nbfEl))
            {
                var nbf = nbfEl.GetInt64();
                if (now + clockSkewSeconds < nbf)
                    return new ValidateResult { IsValid = false, Error = "Token not valid yet (nbf)" };
            }
            
            if (!string.IsNullOrEmpty(expectedIssuer) && root.TryGetProperty("iss", out var issEl))
            {
                if (issEl.GetString() != expectedIssuer)
                    return new ValidateResult { IsValid = false, Error = "Issuer mismatch" };
            }
            if (!string.IsNullOrEmpty(expectedAudience) && root.TryGetProperty("aud", out var audEl))
            {
                if (audEl.GetString() != expectedAudience)
                    return new ValidateResult { IsValid = false, Error = "Audience mismatch" };
            }
            
            var payloadDict = new Dictionary<string, object>(StringComparer.OrdinalIgnoreCase);
            var claims = new List<Claim>();
            foreach (var prop in root.EnumerateObject())
            {
                object value;
                switch (prop.Value.ValueKind)
                {
                    case JsonValueKind.Number:
                        if (prop.Value.TryGetInt64(out long l)) value = l;
                        else if (prop.Value.TryGetDouble(out double d)) value = d;
                        else value = prop.Value.GetRawText();
                        break;
                    case JsonValueKind.String:
                        value = prop.Value.GetString();
                        break;
                    case JsonValueKind.True:
                    case JsonValueKind.False:
                        value = prop.Value.GetBoolean();
                        break;
                    case JsonValueKind.Undefined:
                    case JsonValueKind.Object:
                    case JsonValueKind.Array:
                    case JsonValueKind.Null:
                    default:
                        value = prop.Value.GetRawText();
                        break;
                }
                payloadDict[prop.Name] = value;
                
                switch (prop.Name)
                {
                    case "sub" when value is string s:
                        claims.Add(new Claim(ClaimTypes.NameIdentifier, s));
                        break;
                    case "unique_name" when value is string un:
                        claims.Add(new Claim(ClaimTypes.Name, un));
                        break;
                    case "role" when prop.Value.ValueKind == JsonValueKind.String:
                        claims.Add(new Claim(ClaimTypes.Role, prop.Value.GetString()));
                        break;
                    case "role":
                    {
                        if (prop.Value.ValueKind == JsonValueKind.Array)
                        {
                            foreach (var el in prop.Value.EnumerateArray())
                                if (el.ValueKind == JsonValueKind.String)
                                    claims.Add(new Claim(ClaimTypes.Role, el.GetString()));
                        }

                        break;
                    }
                }
            }

            var identity = new ClaimsIdentity(claims, "jwt");
            var principal = new ClaimsPrincipal(identity);

            return new ValidateResult
            {
                IsValid = true,
                Payload = payloadDict,
                Principal = principal
            };
        }
        catch (Exception ex)
        {
            return new ValidateResult { IsValid = false, Error = $"Exception during validation: {ex.Message}" };
        }
    }
}
