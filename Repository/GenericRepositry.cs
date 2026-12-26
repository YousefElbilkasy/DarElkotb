using System.Linq.Expressions;

namespace DarElkotb.Repository;

public class GenericRepository<TEntity> where TEntity : class
{
  private readonly ApplicationDbContext _context;
  private readonly DbSet<TEntity> _dbSet;

  public GenericRepository(ApplicationDbContext context)
  {
    _context = context;
    _dbSet = _context.Set<TEntity>();
  }

  public async Task<IEnumerable<TEntity>> GetAllAsync() => await _dbSet.ToListAsync();
  public async Task<TEntity?> GetByIdAsync(int id) => await _dbSet.FindAsync(id);
  public async Task<bool> AnyAsync(Expression<Func<TEntity, bool>> predicate) => await _dbSet.AnyAsync(predicate);
  public async Task AddAsync(TEntity entity) => await _dbSet.AddAsync(entity);
  public void Update(TEntity entity) => _dbSet.Update(entity);
  public void Delete(TEntity entity) => _dbSet.Remove(entity);
}