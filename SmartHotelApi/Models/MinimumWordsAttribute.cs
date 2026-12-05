using System.ComponentModel.DataAnnotations;

namespace SmartHotelApi.Models;

public class MinimumWordsAttribute : ValidationAttribute
{
    public override bool IsValid(object? value)
    {
        if (value is not string text)
            return false;

        return text.Trim().Split(' ', StringSplitOptions.RemoveEmptyEntries).Length >= 2;
    }
}