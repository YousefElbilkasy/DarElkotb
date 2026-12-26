using System.ComponentModel.DataAnnotations;

namespace DarElkotb.ViewModels.CatalogueDTOs;

public class AuthorViewModel
{
  [Display(Name = "اسم المؤلف"),
  Required(ErrorMessage = "هذا الحقل مطلوب"),
  MaxLength(250, ErrorMessage = "الحد المسموح به 250 حرف")]
  public string Name { get; set; } = string.Empty;

  [Display(Name = "نبذة عن المؤلف (اختياري)"),
  DataType(DataType.MultilineText),
  MaxLength(2500, ErrorMessage = "الحد المسموح به 2500 حرف")]
  public string? Bio { get; set; }
}
