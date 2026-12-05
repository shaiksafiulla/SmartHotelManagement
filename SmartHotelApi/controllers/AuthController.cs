
using Microsoft.AspNetCore.Mvc;
using Microsoft.IdentityModel.Tokens;
using SmartHotel.Domain.Entities;
using SmartHotelApi.Models;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using SmartHotel.Infrastructure.Persistence;
using System.Security.Cryptography;
using Microsoft.EntityFrameworkCore;

namespace SmartHotelApi.Controllers;

[ApiController]
[Route("api/[controller]")]
public class AuthController : ControllerBase
{
    private readonly IConfiguration _configuration;
    private readonly HotelDbContext _context;

    public AuthController(IConfiguration configuration, HotelDbContext context)
    {
        _configuration = configuration;
        _context = context;
    }
//     [HttpPost("login")]
    //     public IActionResult Login(LoginRequest request)
    //     {

    //         if (request.Username != "admin" ||
    //             request.Password != "Admin@123")
    //         {
    //             return Unauthorized("Invalid username or password.");
    //         }

    //         var jwtSettings = _configuration.GetSection("Jwt");

    //         var key = new SymmetricSecurityKey(
    //             Encoding.UTF8.GetBytes(jwtSettings["Key"]!)
    //         );

    //         var credentials = new SigningCredentials(
    //             key,
    //             SecurityAlgorithms.HmacSha256
    //         );
    // //Adds user identity and role information
    //         var claims = new[]
    //         {
    //             new Claim(ClaimTypes.Name, request.Username),
    //             new Claim(ClaimTypes.Role, "Admin")
    //         };

    //         var expiry = DateTime.UtcNow.AddMinutes(
    //             Convert.ToDouble(jwtSettings["ExpiryMinutes"])
    //         );

    //         var token = new JwtSecurityToken(
    //             issuer: jwtSettings["Issuer"],
    //             audience: jwtSettings["Audience"],
    //             claims: claims,
    //             expires: expiry,
    //             signingCredentials: credentials //Defines how the token is signed
    //         );

    //         var generatedToken = new JwtSecurityTokenHandler()
    //             .WriteToken(token); //Converts the JWT into a string

    //         return Ok(new
    //         {
    //             token = generatedToken,
    //             expiration = expiry
    //         });
    //     }

    [HttpPost("login")]
    public async Task<IActionResult> Login(LoginRequest request)
    {
        string role;
        
        if (request.Username == "admin" &&
     request.Password == "Admin@123")
        {
            role = "Admin";
        }
        else if (request.Username == "receptionist" &&
                 request.Password == "Reception@123")
        {
            role = "Receptionist";
        }
        else
        {
            return Unauthorized("Invalid username or password.");
        }

        var jwtSettings = _configuration.GetSection("Jwt");

        var key = new SymmetricSecurityKey(
            Encoding.UTF8.GetBytes(jwtSettings["Key"]!)
        );

        var credentials = new SigningCredentials(
            key,
            SecurityAlgorithms.HmacSha256
        );
        var department = request.Username == "admin"
            ? "Reservations"
            : "FrontDesk";
        var claims = new[]
        {
            new Claim(ClaimTypes.Name, request.Username),
            new Claim(ClaimTypes.Role, role),
             new Claim("Department", department)
        };

        var expiry = DateTime.UtcNow.AddMinutes(
            Convert.ToDouble(jwtSettings["ExpiryMinutes"])
        );

        var token = new JwtSecurityToken(
            issuer: jwtSettings["Issuer"],
            audience: jwtSettings["Audience"],
            claims: claims,
            expires: expiry,
            signingCredentials: credentials
        );

        var generatedToken = new JwtSecurityTokenHandler()
            .WriteToken(token);

        //refresh token
        // Generate a secure random refresh token
        var refreshToken = Convert.ToBase64String(
            RandomNumberGenerator.GetBytes(64)
        );

        // Hash the refresh token before storing it
        var tokenHash = Convert.ToHexString(
            SHA256.HashData(
                Encoding.UTF8.GetBytes(refreshToken)
            )
        );

        // Store the refresh token hash in PostgreSQL
        var refreshTokenEntity = new RefreshToken
        {
            Username = request.Username,
            TokenHash = tokenHash,
            CreatedAtUtc = DateTime.UtcNow,
            ExpiresAtUtc = DateTime.UtcNow.AddDays(7)
        };

        _context.RefreshTokens.Add(refreshTokenEntity);

        await _context.SaveChangesAsync();

        return Ok(new
        {
            accessToken = generatedToken,
            refreshToken = refreshToken,
            accessTokenExpiration = expiry,
            refreshTokenExpiration = refreshTokenEntity.ExpiresAtUtc
        });
    }

    
  
    
    [HttpPost("refresh")]
    public async Task<IActionResult> Refresh(RefreshRequest request)
    {
        // 1. Hash the refresh token received from the client
        var tokenHash = Convert.ToHexString(
            SHA256.HashData(
                Encoding.UTF8.GetBytes(request.RefreshToken)
            )
        );
        Console.WriteLine($"Received Token Hash: {tokenHash}");
        // 2. Find the matching token in PostgreSQL
        var existingToken = await _context.RefreshTokens
            .FirstOrDefaultAsync(t => t.TokenHash == tokenHash);

        var latestToken = await _context.RefreshTokens
    .OrderByDescending(t => t.Id)
    .FirstOrDefaultAsync();


        // 3. Validate the refresh token
        var now = DateTime.UtcNow;

        if (existingToken == null ||
            existingToken.RevokedAtUtc != null ||
            existingToken.ExpiresAtUtc <= now)
        {
            return Unauthorized("Invalid or expired refresh token.");
        }

        // 4. Recreate the user's claims
        var role = existingToken.Username == "admin"
            ? "Admin"
            : "Receptionist";

        var department = existingToken.Username == "admin"
            ? "Reservations"
            : "FrontDesk";

        var claims = new[]
        {
        new Claim(ClaimTypes.Name, existingToken.Username),
        new Claim(ClaimTypes.Role, role),
        new Claim("Department", department)
    };

        // 5. Generate a new access token
        var jwtSettings = _configuration.GetSection("Jwt");

        var key = new SymmetricSecurityKey(
            Encoding.UTF8.GetBytes(jwtSettings["Key"]!)
        );

        var credentials = new SigningCredentials(
            key,
            SecurityAlgorithms.HmacSha256
        );

        var accessExpiry = now.AddMinutes(
            Convert.ToDouble(jwtSettings["ExpiryMinutes"])
        );

        var jwt = new JwtSecurityToken(
            issuer: jwtSettings["Issuer"],
            audience: jwtSettings["Audience"],
            claims: claims,
            expires: accessExpiry,
            signingCredentials: credentials
        );

        var newAccessToken = new JwtSecurityTokenHandler()
            .WriteToken(jwt);

        // 6. Generate a new refresh token
        var newRefreshToken = Convert.ToBase64String(
            RandomNumberGenerator.GetBytes(64)
        );

        var newRefreshTokenHash = Convert.ToHexString(
            SHA256.HashData(
                Encoding.UTF8.GetBytes(newRefreshToken)
            )
        );

        // 7. Revoke the old token
        existingToken.RevokedAtUtc = now;

        // 8. Store the new refresh token hash
        var refreshTokenEntity = new RefreshToken
        {
            Username = existingToken.Username,
            TokenHash = newRefreshTokenHash,
            CreatedAtUtc = now,
            ExpiresAtUtc = now.AddDays(7)
        };

        _context.RefreshTokens.Add(refreshTokenEntity);

        await _context.SaveChangesAsync();

        // 9. Return the new tokens
        return Ok(new
        {
            accessToken = newAccessToken,
            refreshToken = newRefreshToken,
            accessTokenExpiration = accessExpiry,
            refreshTokenExpiration = refreshTokenEntity.ExpiresAtUtc
        });
    }

}
