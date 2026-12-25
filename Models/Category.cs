namespace KisiselButceTakip.Models;

/// <summary>
/// Gelir ve gider işlemlerini gruplamak için kullanılan kategori varlığıdır.
/// </summary>
public class Category : BaseEntity
{
    private string _name = string.Empty;
    private CategoryType _type;

    public Category()
    {
    }

    public Category(string name, CategoryType type)
    {
        Name = name;
        Type = type;
    }

    public string Name
    {
        get => _name;
        set
        {
            if (string.IsNullOrWhiteSpace(value))
            {
                throw new ArgumentException("Kategori adı boş olamaz.", nameof(Name));
            }

            _name = value.Trim();
        }
    }

    public CategoryType Type
    {
        get => _type;
        set
        {
            if (!Enum.IsDefined(typeof(CategoryType), value))
            {
                throw new ArgumentOutOfRangeException(nameof(Type), "Geçerli bir kategori türü seçilmelidir.");
            }

            _type = value;
        }
    }

    public ICollection<Transaction> Transactions { get; set; } = new List<Transaction>();

    public ICollection<Budget> Budgets { get; set; } = new List<Budget>();

    public override string GetSummary() => $"{Name} ({Type})";
}
