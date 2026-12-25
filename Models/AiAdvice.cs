namespace KisiselButceTakip.Models;

/// <summary>
/// Yapay zeka sağlayıcıları tarafından üretilen aylık bütçe tavsiyelerini saklar.
/// </summary>
public class AiAdvice : BaseEntity
{
    private DateTime _createdAt = DateTime.Now;
    private int _month;
    private int _year;
    private string _text = string.Empty;
    private string _source = string.Empty;

    public AiAdvice()
    {
    }

    public AiAdvice(int month, int year, string text, string source, DateTime? createdAt = null)
    {
        Month = month;
        Year = year;
        Text = text;
        Source = source;
        CreatedAt = createdAt ?? DateTime.Now;
    }

    public DateTime CreatedAt
    {
        get => _createdAt;
        set
        {
            if (value == default)
            {
                throw new ArgumentException("Geçerli bir oluşturulma tarihi girilmelidir.", nameof(CreatedAt));
            }

            _createdAt = value;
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

    public string Text
    {
        get => _text;
        set
        {
            if (string.IsNullOrWhiteSpace(value))
            {
                throw new ArgumentException("Tavsiye metni boş olamaz.", nameof(Text));
            }

            _text = value.Trim();
        }
    }

    public string Source
    {
        get => _source;
        set
        {
            if (string.IsNullOrWhiteSpace(value))
            {
                throw new ArgumentException("Sağlayıcı bilgisi boş olamaz.", nameof(Source));
            }

            _source = value.Trim();
        }
    }

    public override string GetSummary() => $"[{Source}] {Month:D2}/{Year} - {CreatedAt:dd.MM.yyyy HH:mm}";
}
