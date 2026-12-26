namespace DarElkotb.Services;

public class CategoryService(UnitOfRepositories repositories) : ICategoryService
{
  public async Task<IEnumerable<Category>> GetAll() =>
    (await repositories.Categories.GetAllAsync()).OrderBy(c => c.Name, StringComparer.OrdinalIgnoreCase);

  public async Task<Category?> GetById(int id) => await repositories.Categories.GetByIdAsync(id);

  public async Task Add(CategoryViewModel category)
  {
    await repositories.Categories.AddAsync(new Category { Name = category.Name.Trim() });
    await repositories.SaveChangesAsync();
  }

  public async Task<bool> Update(int id, CategoryViewModel category)
  {
    var existing = await GetById(id);
    if (existing is null)
      return false;

    existing.Name = category.Name.Trim();
    await repositories.SaveChangesAsync();
    return true;
  }

  public Task<DeletionResult> Delete(int id) =>
    repositories.DeleteUnlessItHasBooksAsync(repositories.Categories, id, c => c.Id == id && c.Books.Any());
}
