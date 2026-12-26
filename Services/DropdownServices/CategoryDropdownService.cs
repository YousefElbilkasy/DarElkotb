using Microsoft.AspNetCore.Mvc.Rendering;

namespace DarElkotb.Services.DropDownServices;

public class CategoryDropdownService(UnitOfRepositories repositories) : IDropDownService<Category>
{
  public async Task<IEnumerable<SelectListItem>> GetSelectList()
  {
    var categories = await repositories.Categories.GetAllAsync();
      return categories.Select(c => new SelectListItem()
      {
        Text = c.Name,
        Value = c.Id.ToString()
      })
      .OrderBy(c => c.Text, StringComparer.OrdinalIgnoreCase)
      .ToList();
  }
}
