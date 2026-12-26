using System.ComponentModel.DataAnnotations;

namespace DarElkotb.Attributes;

public class AllowedSizeAttribute(int maxSizeInBytes) : ValidationAttribute
{
  protected override ValidationResult? IsValid(object? value, ValidationContext validationContext)
  {
    if (value is IFormFile file && file.Length > maxSizeInBytes)
      return new ValidationResult($"الحد الأقصى لحجم الملف هو {maxSizeInBytes / 1024 / 1024} ميجابايت");

    return ValidationResult.Success;
  }
}
