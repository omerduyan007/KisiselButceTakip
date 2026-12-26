namespace KisiselButceTakip.Services;

/// <summary>
/// Aylık finansal özet üzerinden tasarruf ve bütçe önerisi üreten danışman sağlayıcıları için ortak arayüzdür.
/// </summary>
public interface IAdvisor
{
    string Name { get; }

    Task<string> GetAdviceAsync(MonthlySummary summary);
}
