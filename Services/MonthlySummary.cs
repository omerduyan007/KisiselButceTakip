using KisiselButceTakip.Models;

namespace KisiselButceTakip.Services;

/// <summary>
/// Seçili ay için kişisel detay içermeyen toplam gelir, gider, kategori dağılımı ve bütçe özetini taşır.
/// </summary>
public class MonthlySummary
{
    public int Year { get; set; }

    public int Month { get; set; }

    public decimal TotalIncome { get; set; }

    public decimal TotalExpense { get; set; }

    public Dictionary<string, decimal> ExpenseByCategory { get; set; } = new();

    public List<BudgetSummary> Budgets { get; set; } = [];

    public static MonthlySummary Create(
        int year,
        int month,
        List<Transaction> transactions,
        List<BudgetSummary> budgets)
    {
        ArgumentNullException.ThrowIfNull(transactions);
        ArgumentNullException.ThrowIfNull(budgets);

        // SQLite decimal kısıtı nedeniyle tüm toplamlar ve sıralamalar bellekte hesaplanır.
        decimal totalIncome = transactions
            .Where(t => t.Category?.Type == CategoryType.Gelir)
            .Sum(t => t.Amount);

        List<Transaction> expenses = transactions
            .Where(t => t.Category?.Type == CategoryType.Gider)
            .ToList();

        decimal totalExpense = expenses.Sum(t => t.Amount);

        Dictionary<string, decimal> expenseByCategory = expenses
            .GroupBy(t => t.Category?.Name ?? $"Kategori #{t.CategoryId}")
            .OrderByDescending(g => g.Sum(t => t.Amount))
            .ToDictionary(g => g.Key, g => g.Sum(t => t.Amount));

        return new MonthlySummary
        {
            Year = year,
            Month = month,
            TotalIncome = totalIncome,
            TotalExpense = totalExpense,
            ExpenseByCategory = expenseByCategory,
            Budgets = budgets
        };
    }
}
