using Microsoft.EntityFrameworkCore;
using SmartHotelApi.Models;

namespace SmartHotelApi.Data;

public class HotelDbContext : DbContext
{
    public HotelDbContext(DbContextOptions<HotelDbContext> options)
        : base(options)
    {
    }
     public DbSet<Hotel> Hotels { get; set; }
     public DbSet<RefreshToken> RefreshTokens { get; set; }
}