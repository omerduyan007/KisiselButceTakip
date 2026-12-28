using KisiselButceTakip.Data;
using KisiselButceTakip.Models;

namespace KisiselButceTakip.Services;

/// <summary>
/// Aylık bütçe limitlerini yönetir ve seçili ay için kategori bazlı harcama durumunu hesaplar.
/// </summary>
public class BudgetService
{
    public ServiceResult<List<BudgetSummary>> GetMonthlyBudgetStatus(int year, int month)
    {
        try
        {
            using AppDbContext context = new();
            BudgetRepository budgetRepository = new(context);
            TransactionRepository transactionRepository = new(context);

            List<Budget> budgets = budgetRepository.GetByMonth(year, month);
            List<Transaction> transactions = transactionRepository.GetByMonth(year, month);

            // SQLite decimal kısıtı nedeniyle toplamlar bellekte hesaplanır.
            Dictionary<int, decimal> spentByCategory = transactions
                .Where(t => t.Category is null || t.Category.Type == CategoryType.Gider)
                .GroupBy(t => t.CategoryId)
                .ToDictionary(g => g.Key, g => g.Sum(t => t.Amount));

            List<BudgetSummary> summaries = [];

            foreach (Budget budget in budgets)
            {
                decimal spent = spentByCategory.TryGetValue(budget.CategoryId, out decimal total)
                    ? total
                    : 0m;

                decimal remaining = budget.MonthlyLimit - spent;
                decimal percentage = budget.MonthlyLimit > 0m
                    ? Math.Round((spent / budget.MonthlyLimit) * 100m, 2)
                    : 0m;

                BudgetStatus status = percentage > 100m
                    ? BudgetStatus.Aşıldı
                    : percentage > 80m
                        ? BudgetStatus.Uyarı
                        : BudgetStatus.Normal;

                summaries.Add(new BudgetSummary
                {
                    BudgetId = budget.Id,
                    CategoryId = budget.CategoryId,
                    CategoryName = budget.Category?.Name ?? $"Kategori #{budget.CategoryId}",
                    Month = budget.Month,
                    Year = budget.Year,
                    SpentAmount = spent,
                    MonthlyLimit = budget.MonthlyLimit,
                    RemainingAmount = remaining,
                    UsagePercentage = percentage,
                    Status = status
                });
            }

            List<BudgetSummary> ordered = summaries
                .OrderBy(s => s.CategoryName)
                .ToList();

            return ServiceResult<List<BudgetSummary>>.Ok(ordered);
        }
        catch (Exception ex)
        {
            return ServiceResult<List<BudgetSummary>>.Fail($"Bütçe durumu hesaplanırken bir hata oluştu: {ErrorMessages.Clean(ex)}");
        }
    }

    public ServiceResult Add(Budget budget)
    {
        try
        {
            if (budget is null)
            {
                return ServiceResult.Fail("Bütçe bilgisi boş olamaz.");
            }

            using AppDbContext context = new();
            IRepository<Category> categoryRepository = new Repository<Category>(context);
            Category? category = categoryRepository.GetById(budget.CategoryId);
            if (category is null)
            {
                return ServiceResult.Fail("Seçilen kategori bulunamadı.");
            }

            if (category.Type != CategoryType.Gider)
            {
                return ServiceResult.Fail("Bütçe limiti yalnızca gider kategorileri için tanımlanabilir.");
            }

            bool exists = context.Budgets.Any(b =>
                b.CategoryId == budget.CategoryId &&
                b.Month == budget.Month &&
                b.Year == budget.Year);

            if (exists)
            {
                return ServiceResult.Fail("Bu kategori ve dönem için zaten bir bütçe limiti tanımlı.");
            }

            Budget entityToAdd = new(budget.CategoryId, budget.Month, budget.Year, budget.MonthlyLimit)
            {
                Category = null
            };

            BudgetRepository budgetRepository = new(context);
            budgetRepository.Add(entityToAdd);

            return ServiceResult.Ok("Bütçe limiti başarıyla eklendi.");
        }
        catch (ArgumentException ex)
        {
            return ServiceResult.Fail(ErrorMessages.Clean(ex));
        }
        catch (Exception ex)
        {
            return ServiceResult.Fail($"Bütçe limiti eklenirken bir hata oluştu: {ErrorMessages.Clean(ex)}");
        }
    }

    public ServiceResult Update(Budget budget)
    {
        try
        {
            if (budget is null || budget.Id <= 0)
            {
                return ServiceResult.Fail("Güncellenecek bütçe kaydı geçersiz.");
            }

            using AppDbContext context = new();
            IRepository<Category> categoryRepository = new Repository<Category>(context);
            Category? category = categoryRepository.GetById(budget.CategoryId);
            if (category is null)
            {
                return ServiceResult.Fail("Seçilen kategori bulunamadı.");
            }

            if (category.Type != CategoryType.Gider)
            {
                return ServiceResult.Fail("Bütçe limiti yalnızca gider kategorileri için tanımlanabilir.");
            }

            if (!context.Budgets.Any(b => b.Id == budget.Id))
            {
                return ServiceResult.Fail("Güncellenecek bütçe kaydı bulunamadı.");
            }

            bool duplicateExists = context.Budgets.Any(b =>
                b.Id != budget.Id &&
                b.CategoryId == budget.CategoryId &&
                b.Month == budget.Month &&
                b.Year == budget.Year);

            if (duplicateExists)
            {
                return ServiceResult.Fail("Bu kategori ve dönem için zaten başka bir bütçe limiti tanımlı.");
            }

            Budget entityToUpdate = new(budget.CategoryId, budget.Month, budget.Year, budget.MonthlyLimit)
            {
                Id = budget.Id,
                Category = null
            };

            BudgetRepository budgetRepository = new(context);
            budgetRepository.Update(entityToUpdate);

            return ServiceResult.Ok("Bütçe limiti başarıyla güncellendi.");
        }
        catch (ArgumentException ex)
        {
            return ServiceResult.Fail(ErrorMessages.Clean(ex));
        }
        catch (Exception ex)
        {
            return ServiceResult.Fail($"Bütçe limiti güncellenirken bir hata oluştu: {ErrorMessages.Clean(ex)}");
        }
    }

    public ServiceResult Delete(int id)
    {
        try
        {
            if (id <= 0)
            {
                return ServiceResult.Fail("Geçerli bir bütçe kaydı seçilmelidir.");
            }

            using AppDbContext context = new();
            BudgetRepository budgetRepository = new(context);
            if (budgetRepository.GetById(id) is null)
            {
                return ServiceResult.Fail("Silinecek bütçe kaydı bulunamadı.");
            }

            budgetRepository.Delete(id);
            return ServiceResult.Ok("Bütçe limiti başarıyla silindi.");
        }
        catch (Exception ex)
        {
            return ServiceResult.Fail($"Bütçe limiti silinirken bir hata oluştu: {ErrorMessages.Clean(ex)}");
        }
    }
}
