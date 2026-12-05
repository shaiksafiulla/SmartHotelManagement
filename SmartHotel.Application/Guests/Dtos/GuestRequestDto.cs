using System.ComponentModel.DataAnnotations;

namespace SmartHotel.Application.Guests.Dtos;

public class GuestRequestDto
{
    [Required]
    [StringLength(100, MinimumLength = 1)]
    public string FirstName { get; set; } = string.Empty;

    [Required]
    [StringLength(100, MinimumLength = 1)]
    public string LastName { get; set; } = string.Empty;

    [Required]
    [EmailAddress]
    [StringLength(254)]
    public string Email { get; set; } = string.Empty;

    [Required]
    [RegularExpression(
        @"^\+?[0-9\s\-()]{7,20}$",
        ErrorMessage = "Enter a valid phone number."
    )]
    public string PhoneNumber { get; set; } = string.Empty;

    [StringLength(100)]
    public string Nationality { get; set; } = string.Empty;
}