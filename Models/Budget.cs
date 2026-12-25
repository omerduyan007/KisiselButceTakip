namespace KisiselButceTakip.Models;

/// <summary>
/// Belirli bir kategori için ay ve yıl bazında tanımlanan harcama limitini temsil eder.
/// </summary>
public class Budget : BaseEntity
{
    private int _categoryId;
    private int _month;
    private int _year;
    private decimal _monthlyLimit;

    public Budget()
    {
    }

    public Budget(int categoryId, int month, int year, decimal monthlyLimit)
    {
        CategoryId = categoryId;
        Month = month;
        Year = year;
        MonthlyLimit = monthlyLimit;
    }

    public int CategoryId
    {
        get => _categoryId;
        set
        {
            if (value <= 0)
            {
                throw new ArgumentOutOfRangeException(nameof(CategoryId), "Geçerli bir kategori seçilmelidir.");
            }

            _categoryId = value;
        }
    }

    public int Month
    {
        get => _month;
        set
        {
            if (value < 1 || value > 12)
            {
                throw new ArgumentOutOfRangeException(nameof(Month), "Ay değeri 1 ile 12 arasında olmalıdır.");
            }

            _month = value;
        }
    }

    public int Year
    {
        get => _year;
        set
        {
            if (value < 2000 || value > 2100)
            {
                throw new ArgumentOutOfRangeException(nameof(Year), "Yıl değeri 2000 ile 2100 arasında olmalıdır.");
            }

            _year = value;
        }
    }

    public decimal MonthlyLimit
    {
        get => _monthlyLimit;
        set
        {
            if (value <= 0)
            {
                throw new ArgumentOutOfRangeException(nameof(MonthlyLimit), "Aylık bütçe limiti 0'dan büyük olmalıdır.");
            }

            _monthlyLimit = value;
        }
    }

    public Category? Category { get; set; }

    public override string GetSummary() => $"{Month:D2}/{Year} - Limit: {MonthlyLimit:N2} TL";
}
