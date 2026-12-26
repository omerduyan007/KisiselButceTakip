namespace KisiselButceTakip.Services;

/// <summary>
/// Bir yapay zeka veya dış öneri sağlayıcısı erişilemez olduğunda fırlatılan özel istisna sınıfıdır.
/// </summary>
public class AdvisorUnavailableException : Exception
{
    public AdvisorUnavailableException(string message)
        : base(message)
    {
    }

    public AdvisorUnavailableException(string message, Exception innerException)
        : base(message, innerException)
    {
    }
}
