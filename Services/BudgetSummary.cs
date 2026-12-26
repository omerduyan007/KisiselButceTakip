namespace KisiselButceTakip.Services;

/// <summary>
/// Seçili ay için bir kategorinin bütçe limiti, toplam harcaması, kalan tutarı ve durum özetini tutar.
/// </summary>
public class BudgetSummary
{
    public int BudgetId { get; set; }

    public int CategoryId { get; set; }

    public string CategoryName { get; set; } = string.Empty;

    public int Month { get; set; }

    public int Year { get; set; }

    public decimal SpentAmount { get; set; }

    public decimal MonthlyLimit { get; set; }

    public decimal RemainingAmount { get; set; }

    public decimal UsagePercentage { get; set; }

    public BudgetStatus Status { get; set; }
}
