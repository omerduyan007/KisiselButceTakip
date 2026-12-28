using System.Text;

namespace KisiselButceTakip.Services;

/// <summary>
/// İnternet bağlantısı gerektirmeden finansal kurallara göre aylık bütçe ve tasarruf önerileri üreten danışmandır.
/// </summary>
public class RuleBasedAdvisor : IAdvisor
{
    private static readonly HashSet<string> FixedExpenseCategories = new(StringComparer.OrdinalIgnoreCase)
    {
        "Kira",
        "Fatura",
        "Faturalar",
        "Aidat",
        "Sigorta",
        "Kredi"
    };

    public string Name => "Kural tabanlı";

    public Task<string> GetAdviceAsync(MonthlySummary summary)
    {
        ArgumentNullException.ThrowIfNull(summary);

        List<string> lines = [];

        if (summary.TotalIncome == 0m && summary.TotalExpense == 0m)
        {
            lines.Add($"• {summary.Month:D2}/{summary.Year} dönemi için kayıtlı gelir veya gider bulunmuyor.");
            lines.Add("• Düzenli gelir ve harcama girişi yaptıkça size özel analizler oluşturabilirsiniz.");
            return Task.FromResult(string.Join(Environment.NewLine, lines));
        }

        // 1. Gider > Gelir uyarısı
        if (summary.TotalExpense > summary.TotalIncome)
        {
            decimal deficit = summary.TotalExpense - summary.TotalIncome;
            lines.Add($"• Uyarı: Toplam gideriniz ({summary.TotalExpense:N2} TL), gelirinizi ({summary.TotalIncome:N2} TL) {deficit:N2} TL aşıyor.");
        }

        // 2. Bütçesi aşılan kategoriler
        List<BudgetSummary> exceededBudgets = summary.Budgets
            .Where(b => b.Status == BudgetStatus.Aşıldı)
            .ToList();

        if (exceededBudgets.Count > 0)
        {
            string exceededNames = string.Join(", ", exceededBudgets.Select(b => $"{b.CategoryName} (%{b.UsagePercentage:N0})"));
            lines.Add($"• Bütçe aşımı tespit edilen kategoriler: {exceededNames}.");
        }

        // 3. Toplam giderin %35'inden fazlasını oluşturan kategoriler
        HashSet<string> reportedCategories = new(StringComparer.OrdinalIgnoreCase);
        if (summary.TotalExpense > 0m)
        {
            List<KeyValuePair<string, decimal>> dominantCategories = summary.ExpenseByCategory
                .Where(kv => (kv.Value / summary.TotalExpense) > 0.35m)
                .ToList();

            foreach (KeyValuePair<string, decimal> item in dominantCategories)
            {
                decimal share = Math.Round((item.Value / summary.TotalExpense) * 100m, 1);
                reportedCategories.Add(item.Key);

                if (FixedExpenseCategories.Contains(item.Key))
                {
                    lines.Add($"• \"{item.Key}\" harcamaları ({item.Value:N2} TL), toplam giderinizin %{share:N1} oranında payına sahip; sabit bir gider olduğu için azaltması zordur.");
                }
                else
                {
                    lines.Add($"• \"{item.Key}\" harcamaları ({item.Value:N2} TL), toplam giderinizin %{share:N1} oranında payına sahip.");
                }
            }
        }

        // 4. Tasarruf oranı
        if (summary.TotalIncome > 0m)
        {
            decimal savingsRate = Math.Round(((summary.TotalIncome - summary.TotalExpense) / summary.TotalIncome) * 100m, 1);
            string evaluation = savingsRate >= 20m
                ? "hedef seviyenin üzerinde"
                : savingsRate >= 0m
                    ? "artırılabilir seviyede"
                    : "negatif bölgede";
            lines.Add($"• Tasarruf oranınız %{savingsRate:N1} ({evaluation}).");
        }
        else
        {
            lines.Add("• Bu dönem için gelir kaydı bulunmadığından tasarruf oranı hesaplanamadı.");
        }

        // 5. Somut tasarruf önerileri (2-3 madde)
        KeyValuePair<string, decimal>? topExpense = summary.ExpenseByCategory
            .OrderByDescending(kv => kv.Value)
            .Cast<KeyValuePair<string, decimal>?>()
            .FirstOrDefault();

        if (topExpense.HasValue)
        {
            if (FixedExpenseCategories.Contains(topExpense.Value.Key))
            {
                if (!reportedCategories.Contains(topExpense.Value.Key))
                {
                    decimal fixedShare = summary.TotalExpense > 0m
                        ? Math.Round((topExpense.Value.Value / summary.TotalExpense) * 100m, 1)
                        : 0m;
                    lines.Add($"• \"{topExpense.Value.Key}\" harcamaları ({topExpense.Value.Value:N2} TL), toplam giderinizin %{fixedShare:N1} oranında payına sahip; sabit bir gider olduğu için azaltması zordur.");
                }

                KeyValuePair<string, decimal>? topVariableExpense = summary.ExpenseByCategory
                    .Where(kv => !FixedExpenseCategories.Contains(kv.Key))
                    .OrderByDescending(kv => kv.Value)
                    .Cast<KeyValuePair<string, decimal>?>()
                    .FirstOrDefault();

                if (topVariableExpense.HasValue)
                {
                    decimal targetCut = Math.Round(topVariableExpense.Value.Value * 0.10m, 2);
                    lines.Add($"• Öneri: Değişken giderler arasında en yüksek kalem {topVariableExpense.Value.Key} ({topVariableExpense.Value.Value:N2} TL); %10 azaltarak ayda yaklaşık {targetCut:N2} TL tasarruf edebilirsiniz.");
                }
            }
            else
            {
                decimal targetCut = Math.Round(topExpense.Value.Value * 0.10m, 2);
                lines.Add($"• Öneri: En yüksek gider kaleminiz olan \"{topExpense.Value.Key}\" harcamalarını %10 azaltarak ayda yaklaşık {targetCut:N2} TL tasarruf edebilirsiniz.");
            }
        }

        lines.Add("• Öneri: Sabit fatura ve abonelikleri gözden geçirip kullanılmayanları iptal ederek düzenli nakit akışınızı güçlendirin.");
        lines.Add("• Öneri: Maaş veya gelir gününde hedeflediğiniz tasarruf tutarını harcamalardan önce ayrı bir birikim hesabına aktarın.");

        StringBuilder sb = new();
        foreach (string line in lines)
        {
            sb.AppendLine(line);
        }

        return Task.FromResult(sb.ToString().TrimEnd());
    }
}
