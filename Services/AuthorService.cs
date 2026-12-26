namespace DarElkotb.Services;

public class AuthorService(UnitOfRepositories repositories) : IAuthorService
{
  public async Task<IEnumerable<Author>> GetAll() =>
    (await repositories.Authors.GetAllAsync()).OrderBy(a => a.Name, StringComparer.OrdinalIgnoreCase);

  public async Task<Author?> GetById(int id) => await repositories.Authors.GetByIdAsync(id);

  public async Task Add(AuthorViewModel author)
  {
    // The portrait is left to the model's default: there is no uploading yet
    var added = new Author();
    Fill(added, author);

    await repositories.Authors.AddAsync(added);
    await repositories.SaveChangesAsync();
  }

  public async Task<bool> Update(int id, AuthorViewModel author)
  {
    var existing = await GetById(id);
    if (existing is null)
      return false;

    Fill(existing, author);
    await repositories.SaveChangesAsync();
    return true;
  }

  public Task<DeletionResult> Delete(int id) =>
    repositories.DeleteUnlessItHasBooksAsync(repositories.Authors, id, a => a.Id == id && a.Books.Any());

  private static void Fill(Author author, AuthorViewModel form)
  {
    author.Name = form.Name.Trim();
    author.Bio = form.Bio?.Trim() ?? "";
  }
}
