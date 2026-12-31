namespace DarElkotb.ServicesContract;

public interface ICategoryService
{
  Task<IEnumerable<Category>> GetAll();
  Task<Category?> GetById(int id);
  Task Add(CategoryViewModel category);

  /// <summary>False when there is no such Category.</summary>
  Task<bool> Update(int id, CategoryViewModel category);

  Task<DeletionResult> Delete(int id);
}
