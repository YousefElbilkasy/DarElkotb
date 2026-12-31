namespace DarElkotb.ServicesContract;

public interface IPublisherService
{
  Task<IEnumerable<Publisher>> GetAll();
  Task<Publisher?> GetById(int id);
  Task Add(PublisherViewModel publisher);

  /// <summary>False when there is no such Publisher.</summary>
  Task<bool> Update(int id, PublisherViewModel publisher);

  Task<DeletionResult> Delete(int id);
}
