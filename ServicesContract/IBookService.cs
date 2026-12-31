namespace DarElkotb.ServicesContract;

public interface IBookService
{
  Task<IEnumerable<Book>> GetAll();
  Task<Book?> GetById(int id);
  /// <summary>False, with nothing saved, when a chosen Author, Publisher or Category is gone.</summary>
  Task<bool> Add(AddBookViewModel book);

  /// <summary>False, with nothing saved, when a chosen Author, Publisher or Category is gone.</summary>
  Task<bool> Update(EditBookViewModel book);
  Task Delete(int id);
  Task<Book?> GetAnyBook();
}
