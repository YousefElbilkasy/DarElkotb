using System.ComponentModel.DataAnnotations;

namespace DarElkotb.Attributes;

public class AllowedExtensionAttribute(string allowedExtensions) : ValidationAttribute
{
  protected override ValidationResult? IsValid(object? value, ValidationContext validationContext)
  {
    if (value is IFormFile file)
    {
      var extension = Path.GetExtension(file.FileName);

      if (!allowedExtensions.Split(',', StringSplitOptions.TrimEntries).Contains(extension, StringComparer.OrdinalIgnoreCase))
        return new ValidationResult($"الامتدادات المسموح بها: {allowedExtensions}");
    }

    return ValidationResult.Success;
  }
}
