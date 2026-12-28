using KisiselButceTakip.Data;
using KisiselButceTakip.Models;

namespace KisiselButceTakip.Services;

/// <summary>
/// Öncelik sırasına göre danışman sağlayıcılarını deneyerek aylık öneri üretir ve geçmiş kayıtları yönetir.
/// </summary>
public class AdviceService
{
    private readonly TransactionService _transactionService;
    private readonly BudgetService _budgetService;
    private readonly IReadOnlyList<IAdvisor> _advisors;

    public AdviceService()
        : this(
            new TransactionService(),
            new BudgetService(),
            new IAdvisor[] { new GeminiAdvisor(), new RuleBasedAdvisor() })
    {
    }

    public AdviceService(
        TransactionService transactionService,
        BudgetService budgetService,
        IEnumerable<IAdvisor> advisors)
    {
        _transactionService = transactionService ?? throw new ArgumentNullException(nameof(transactionService));
        _budgetService = budgetService ?? throw new ArgumentNullException(nameof(budgetService));
        _advisors = advisors?.ToList() ?? throw new ArgumentNullException(nameof(advisors));
    }

    public async Task<ServiceResult<AiAdvice>> GenerateAsync(int year, int month)
    {
        try
        {
            if (year < 2000 || year > 2100)
            {
                return ServiceResult<AiAdvice>.Fail("Yıl değeri 2000 ile 2100 arasında olmalıdır.");
            }

            if (month < 1 || month > 12)
            {
                return ServiceResult<AiAdvice>.Fail("Ay değeri 1 ile 12 arasında olmalıdır.");
            }

            ServiceResult<List<Transaction>> transactionResult = _transactionService.GetByMonth(year, month);
            if (!transactionResult.Success)
            {
                return ServiceResult<AiAdvice>.Fail(transactionResult.Message);
            }

            ServiceResult<List<BudgetSummary>> budgetResult = _budgetService.GetMonthlyBudgetStatus(year, month);
            if (!budgetResult.Success)
            {
                return ServiceResult<AiAdvice>.Fail(budgetResult.Message);
            }

            MonthlySummary summary = MonthlySummary.Create(
                year,
                month,
                transactionResult.Data ?? [],
                budgetResult.Data ?? []);

            string? generatedText = null;
            string? selectedSource = null;
            string? fallbackReason = null;

            foreach (IAdvisor advisor in _advisors)
            {
                try
                {
                    string text = await advisor.GetAdviceAsync(summary).ConfigureAwait(false);
                    if (!string.IsNullOrWhiteSpace(text))
                    {
                        generatedText = text.Trim();
                        selectedSource = advisor.Name;
                        break;
                    }
                }
                catch (AdvisorUnavailableException ex)
                {
                    fallbackReason ??= ex.Message;
                }
            }

            if (string.IsNullOrWhiteSpace(generatedText) || string.IsNullOrWhiteSpace(selectedSource))
            {
                return ServiceResult<AiAdvice>.Fail("Hiçbir öneri sağlayıcısından yanıt alınamadı.");
            }

            AiAdvice advice = new(month, year, generatedText, selectedSource, DateTime.Now);

            using (AppDbContext context = new())
            {
                IRepository<AiAdvice> repository = new Repository<AiAdvice>(context);
                repository.Add(advice);
            }

            string resultMessage = string.IsNullOrWhiteSpace(fallbackReason)
                ? "Öneri başarıyla oluşturuldu."
                : $"Öneri yedek sağlayıcı ({selectedSource}) ile oluşturuldu. ({fallbackReason})";

            return ServiceResult<AiAdvice>.Ok(advice, resultMessage);
        }
        catch (Exception ex)
        {
            return ServiceResult<AiAdvice>.Fail($"Öneri üretilirken bir hata oluştu: {ErrorMessages.Clean(ex)}");
        }
    }

    public ServiceResult<List<AiAdvice>> GetHistory()
    {
        try
        {
            using AppDbContext context = new();
            IRepository<AiAdvice> repository = new Repository<AiAdvice>(context);
            List<AiAdvice> history = repository
                .GetAll()
                .OrderByDescending(a => a.CreatedAt)
                .ThenByDescending(a => a.Id)
                .ToList();

            return ServiceResult<List<AiAdvice>>.Ok(history);
        }
        catch (Exception ex)
        {
            return ServiceResult<List<AiAdvice>>.Fail($"Öneri geçmişi yüklenirken bir hata oluştu: {ErrorMessages.Clean(ex)}");
        }
    }
}
