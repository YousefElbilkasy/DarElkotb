using Microsoft.AspNetCore.Mvc.Rendering;

namespace DarElkotb.ViewModels.BookDTOs;

/// <summary>The catalogue page: the Books to show and what the Visitor asked for.</summary>
public class BookCatalogueViewModel
{
  public string? Search { get; set; }
  public int? CategoryId { get; set; }
  public IEnumerable<SelectListItem> Categories { get; set; } = [];
  public IReadOnlyList<BookCardForIndexViewModel> Books { get; set; } = [];

  /// <summary>Whether the Visitor asked for less than the whole catalogue.</summary>
  public bool IsNarrowed => CategoryId is not null || !string.IsNullOrWhiteSpace(Search);
}
