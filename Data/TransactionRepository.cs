using KisiselButceTakip.Models;
using Microsoft.EntityFrameworkCore;

namespace KisiselButceTakip.Data;

/// <summary>
/// İşlem (Transaction) kayıtları için ilişkili kategori ve hesap verilerini içeren özel depo sınıfıdır.
/// </summary>
public class TransactionRepository : Repository<Transaction>
{
    public TransactionRepository(AppDbContext context)
        : base(context)
    {
    }

    public override List<Transaction> GetAll()
    {
        return _dbSet
            .AsNoTracking()
            .Include(t => t.Category)
            .Include(t => t.Account)
            .ToList()
            .OrderByDescending(t => t.Date)
            .ThenByDescending(t => t.Id)
            .ToList();
    }

    public List<Transaction> GetByMonth(int year, int month)
    {
        if (year < 2000 || year > 2100)
        {
            throw new ArgumentOutOfRangeException(nameof(year), "Yıl değeri 2000 ile 2100 arasında olmalıdır.");
        }

        if (month < 1 || month > 12)
        {
            throw new ArgumentOutOfRangeException(nameof(month), "Ay değeri 1 ile 12 arasında olmalıdır.");
        }

        DateTime start = new(year, month, 1);
        DateTime nextMonthStart = start.AddMonths(1);

        return _dbSet
            .AsNoTracking()
            .Include(t => t.Category)
            .Include(t => t.Account)
            .Where(t => t.Date >= start && t.Date < nextMonthStart)
            .ToList()
            .OrderByDescending(t => t.Date)
            .ThenByDescending(t => t.Id)
            .ToList();
    }

    public override void Add(Transaction entity)
    {
        ArgumentNullException.ThrowIfNull(entity);

        entity.Category = null;
        entity.Account = null;

        base.Add(entity);
    }

    public override void Update(Transaction entity)
    {
        ArgumentNullException.ThrowIfNull(entity);

        entity.Category = null;
        entity.Account = null;

        base.Update(entity);
    }

    public override void Delete(int id)
    {
        Transaction? entity = GetById(id);
        if (entity is null)
        {
            return;
        }

        entity.Category = null;
        entity.Account = null;

        _dbSet.Remove(entity);
        _context.SaveChanges();
    }
}
