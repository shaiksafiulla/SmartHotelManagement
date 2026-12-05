using Microsoft.EntityFrameworkCore;
using SmartHotel.Domain.Entities;

namespace SmartHotel.Infrastructure.Persistence;

public class HotelDbContext : DbContext
{
    public HotelDbContext(DbContextOptions<HotelDbContext> options)
        : base(options)
    {
    }

    public DbSet<Hotel> Hotels { get; set; }

    public DbSet<RefreshToken> RefreshTokens { get; set; }

    public DbSet<Guest> Guests { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.Entity<Guest>(entity =>
        {
            entity.ToTable("guests", "public");

            entity.HasKey(g => g.Id);

            entity.Property(g => g.Id)
                .HasColumnName("guest_id")
                .ValueGeneratedOnAdd();

            entity.Property(g => g.FirstName)
                .HasColumnName("first_name")
                .HasMaxLength(100)
                .IsRequired();

            entity.Property(g => g.LastName)
                .HasColumnName("last_name")
                .HasMaxLength(100)
                .IsRequired();

            entity.Property(g => g.Email)
                .HasColumnName("email")
                .HasMaxLength(254)
                .IsRequired();

            entity.Property(g => g.PhoneNumber)
                .HasColumnName("phone_number")
                .HasMaxLength(20)
                .IsRequired();

            entity.Property(g => g.Nationality)
                .HasColumnName("nationality")
                .HasMaxLength(100)
                .IsRequired();

            entity.Property(g => g.IsActive)
                .HasColumnName("is_active")
                .HasDefaultValue(true)
                .IsRequired();

            entity.HasIndex(g => g.Email)
                .IsUnique()
                .HasDatabaseName("guests_email_key");
        });
    }
}