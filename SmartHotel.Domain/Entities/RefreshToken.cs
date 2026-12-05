
namespace SmartHotel.Domain.Entities;

public class RefreshToken
{
    public int Id { get; set; }

    // User associated with this refresh token
    public string Username { get; set; } = string.Empty;

    // Store the SHA-256 hash, never the raw token
    public string TokenHash { get; set; } = string.Empty;

    // Token validity
    public DateTime ExpiresAtUtc { get; set; }

    // Token creation time
    public DateTime CreatedAtUtc { get; set; }

    // Null means the token is still active
    public DateTime? RevokedAtUtc { get; set; }
}
