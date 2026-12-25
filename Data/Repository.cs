using KisiselButceTakip.Models;
using Microsoft.EntityFrameworkCore;

namespace KisiselButceTakip.Data;

/// <summary>
/// IRepository arayüzünü Entity Framework Core kullanarak gerçekleştiren generic depo sınıfıdır.
/// </summary>
public class Repository<T> : IRepository<T> where T : BaseEntity
{
    protected readonly AppDbContext _context;
    protected readonly DbSet<T> _dbSet;

    public Repository(AppDbContext context)
    {
        _context = context ?? throw new ArgumentNullException(nameof(context));
        _dbSet = _context.Set<T>();
    }

    public virtual List<T> GetAll()
    {
        return _dbSet.AsNoTracking().ToList();
    }

    public virtual T? GetById(int id)
    {
        if (id <= 0)
        {
            throw new ArgumentOutOfRangeException(nameof(id), "Id değeri 0'dan büyük olmalıdır.");
        }

        return _dbSet.Find(id);
    }

    public virtual void Add(T entity)
    {
        ArgumentNullException.ThrowIfNull(entity);

        _dbSet.Add(entity);
        _context.SaveChanges();
    }

    public virtual void Update(T entity)
    {
        ArgumentNullException.ThrowIfNull(entity);

        _dbSet.Update(entity);
        _context.SaveChanges();
    }

    public virtual void Delete(int id)
    {
        T? entity = GetById(id);
        if (entity is null)
        {
            return;
        }

        _dbSet.Remove(entity);
        _context.SaveChanges();
    }
}
