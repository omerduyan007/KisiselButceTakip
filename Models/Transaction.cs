namespace KisiselButceTakip.Models;

/// <summary>
/// Belirli bir hesaba ve kategoriye bağlı gelir veya gider işlemini temsil eder.
/// </summary>
public class Transaction : BaseEntity
{
    private decimal _amount;
    private DateTime _date = DateTime.Today;
    private string _description = string.Empty;
    private int _categoryId;
    private int _accountId;

    public Transaction()
    {
    }

    public Transaction(decimal amount, DateTime date, string description, int categoryId, int accountId)
    {
        Amount = amount;
        Date = date;
        Description = description;
        CategoryId = categoryId;
        AccountId = accountId;
    }

    public decimal Amount
    {
        get => _amount;
        set
        {
            if (value <= 0)
            {
                throw new ArgumentOutOfRangeException(nameof(Amount), "İşlem tutarı 0'dan büyük olmalıdır.");
            }

            _amount = value;
        }
    }

    public DateTime Date
    {
        get => _date;
        set
        {
            if (value == default)
            {
                throw new ArgumentException("Geçerli bir işlem tarihi girilmelidir.", nameof(Date));
            }

            _date = value;
        }
    }

    public string Description
    {
        get => _description;
        set => _description = value?.Trim() ?? string.Empty;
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

    public int AccountId
    {
        get => _accountId;
        set
        {
            if (value <= 0)
            {
                throw new ArgumentOutOfRangeException(nameof(AccountId), "Geçerli bir hesap seçilmelidir.");
            }

            _accountId = value;
        }
    }

    public Category? Category { get; set; }

    public Account? Account { get; set; }

    public override string GetSummary() => $"{Date:dd.MM.yyyy} - {Amount:N2} TL ({Description})";
}
