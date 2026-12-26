namespace DarElkotb.ServicesContract;

public interface IAuthorService
{
  Task<IEnumerable<Author>> GetAll();
  Task<Author?> GetById(int id);
  Task Add(AuthorViewModel author);

  /// <summary>False when there is no such Author.</summary>
  Task<bool> Update(int id, AuthorViewModel author);

  Task<DeletionResult> Delete(int id);
}
