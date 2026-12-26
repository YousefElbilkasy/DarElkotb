namespace DarElkotb.Services;

public class PublisherService(UnitOfRepositories repositories) : IPublisherService
{
  public async Task<IEnumerable<Publisher>> GetAll() =>
    (await repositories.Publishers.GetAllAsync()).OrderBy(p => p.Name, StringComparer.OrdinalIgnoreCase);

  public async Task<Publisher?> GetById(int id) => await repositories.Publishers.GetByIdAsync(id);

  public async Task Add(PublisherViewModel publisher)
  {
    var added = new Publisher();
    Fill(added, publisher);

    await repositories.Publishers.AddAsync(added);
    await repositories.SaveChangesAsync();
  }

  public async Task<bool> Update(int id, PublisherViewModel publisher)
  {
    var existing = await GetById(id);
    if (existing is null)
      return false;

    Fill(existing, publisher);
    await repositories.SaveChangesAsync();
    return true;
  }

  public Task<DeletionResult> Delete(int id) =>
    repositories.DeleteUnlessItHasBooksAsync(repositories.Publishers, id, p => p.Id == id && p.Books.Any());

  // The database has no nulls in these columns: a field left empty is stored as an empty string
  private static void Fill(Publisher publisher, PublisherViewModel form)
  {
    publisher.Name = form.Name.Trim();
    publisher.Description = form.Description?.Trim() ?? "";
    publisher.ContactEmail = form.ContactEmail?.Trim() ?? "";
    publisher.Address = form.Address?.Trim() ?? "";
  }
}
