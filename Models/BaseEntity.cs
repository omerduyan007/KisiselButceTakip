namespace KisiselButceTakip.Models;

/// <summary>
/// Tüm veritabanı varlık sınıflarının türediği soyut temel sınıftır.
/// </summary>
public abstract class BaseEntity
{
    private int _id;

    protected BaseEntity()
    {
    }

    public int Id
    {
        get => _id;
        set
        {
            if (value < 0)
            {
                throw new ArgumentOutOfRangeException(nameof(Id), "Id değeri negatif olamaz.");
            }

            _id = value;
        }
    }

    public virtual string GetSummary() => $"Kayıt #{Id}";

    public override string ToString() => GetSummary();
}
