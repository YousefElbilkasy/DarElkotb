using System.ComponentModel.DataAnnotations;

namespace DarElkotb.ViewModels.CatalogueDTOs;

public class PublisherViewModel
{
  [Display(Name = "اسم الناشر"),
  Required(ErrorMessage = "هذا الحقل مطلوب"),
  MaxLength(250, ErrorMessage = "الحد المسموح به 250 حرف")]
  public string Name { get; set; } = string.Empty;

  [Display(Name = "الوصف (اختياري)"),
  DataType(DataType.MultilineText),
  MaxLength(2500, ErrorMessage = "الحد المسموح به 2500 حرف")]
  public string? Description { get; set; }

  [Display(Name = "البريد الإلكتروني (اختياري)"),
  DataType(DataType.EmailAddress),
  EmailAddress(ErrorMessage = "اكتب بريدًا إلكترونيًا صحيحًا"),
  MaxLength(700, ErrorMessage = "الحد المسموح به 700 حرف")]
  public string? ContactEmail { get; set; }

  [Display(Name = "العنوان (اختياري)"),
  MaxLength(500, ErrorMessage = "الحد المسموح به 500 حرف")]
  public string? Address { get; set; }
}
