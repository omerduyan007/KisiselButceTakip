using KisiselButceTakip.Models;
using Microsoft.EntityFrameworkCore;

namespace KisiselButceTakip.Data;

/// <summary>
/// Aylık bütçe (Budget) kayıtları için kategori bilgisiyle çalışan özel depo sınıfıdır.
/// </summary>
public class BudgetRepository : Repository<Budget>
{
    public BudgetRepository(AppDbContext context)
        : base(context)
    {
    }

    public override List<Budget> GetAll()
    {
        return _dbSet
            .AsNoTracking()
            .Include(b => b.Category)
            .ToList();
    }

    public List<Budget> GetByMonth(int year, int month)
    {
        if (year < 2000 || year > 2100)
        {
            throw new ArgumentOutOfRangeException(nameof(year), "Yıl değeri 2000 ile 2100 arasında olmalıdır.");
        }

        if (month < 1 || month > 12)
        {
            throw new ArgumentOutOfRangeException(nameof(month), "Ay değeri 1 ile 12 arasında olmalıdır.");
        }

        return _dbSet
            .AsNoTracking()
            .Include(b => b.Category)
            .Where(b => b.Year == year && b.Month == month)
            .ToList();
    }

    public override void Add(Budget entity)
    {
        ArgumentNullException.ThrowIfNull(entity);

        entity.Category = null;

        base.Add(entity);
    }

    public override void Update(Budget entity)
    {
        ArgumentNullException.ThrowIfNull(entity);

        entity.Category = null;

        base.Update(entity);
    }
}
