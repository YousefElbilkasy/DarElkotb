using Microsoft.AspNetCore.Mvc.Rendering;

namespace DarElkotb.Services.DropDownServices;

public class PublisherDropdownService(UnitOfRepositories repositories) : IDropDownService<Publisher>
{
  public async Task<IEnumerable<SelectListItem>> GetSelectList()
  {
    var publishers = await repositories.Publishers.GetAllAsync();
    return publishers.Select(c => new SelectListItem()
    {
      Text = c.Name,
      Value = c.Id.ToString()
    })
    .OrderBy(c => c.Text, StringComparer.OrdinalIgnoreCase)
    .ToList();
  }
}
