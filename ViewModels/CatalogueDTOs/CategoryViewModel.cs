using System.ComponentModel.DataAnnotations;

namespace DarElkotb.ViewModels.CatalogueDTOs;

public class CategoryViewModel
{
  [Display(Name = "اسم التصنيف"),
  Required(ErrorMessage = "هذا الحقل مطلوب"),
  MaxLength(250, ErrorMessage = "الحد المسموح به 250 حرف")]
  public string Name { get; set; } = string.Empty;
}
