using KisiselButceTakip.Models;

namespace KisiselButceTakip.Data;

/// <summary>
/// Veritabanını ilk açılışta oluşturur ve örnek başlangıç verilerini (seed) ekler.
/// </summary>
public static class DbInitializer
{
    public static void Initialize(AppDbContext context)
    {
        ArgumentNullException.ThrowIfNull(context);

        context.Database.EnsureCreated();

        if (context.Categories.Any() || context.Accounts.Any() || context.Transactions.Any())
        {
            return;
        }

        // Örnek kategoriler
        Category catMaas = new("Maaş", CategoryType.Gelir);
        Category catFreelance = new("Freelance Gelir", CategoryType.Gelir);
        Category catYatirim = new("Yatırım Geliri", CategoryType.Gelir);

        Category catMarket = new("Market", CategoryType.Gider);
        Category catKira = new("Kira", CategoryType.Gider);
        Category catFaturalar = new("Faturalar", CategoryType.Gider);
        Category catUlasim = new("Ulaşım", CategoryType.Gider);
        Category catYemeIcme = new("Yeme-İçme", CategoryType.Gider);
        Category catSaglik = new("Sağlık", CategoryType.Gider);
        Category catEglence = new("Eğlence", CategoryType.Gider);

        List<Category> categories =
        [
            catMaas, catFreelance, catYatirim,
            catMarket, catKira, catFaturalar, catUlasim, catYemeIcme, catSaglik, catEglence
        ];
        context.Categories.AddRange(categories);

        // Örnek hesaplar
        Account accNakit = new("Nakit", 2500m);
        Account accBanka = new("Vadesiz Banka Hesabı", 15000m);
        Account accKrediKarti = new("Kredi Kartı", 0m);
        Account accBirikim = new("Birikim Hesabı", 30000m);

        List<Account> accounts = [accNakit, accBanka, accKrediKarti, accBirikim];
        context.Accounts.AddRange(accounts);

        context.SaveChanges();

        // Son 3 ay için örnek işlemler (ay başına 12 kayıt -> toplam 36 kayıt)
        DateTime today = DateTime.Today;
        List<Transaction> transactions = [];

        for (int monthOffset = -2; monthOffset <= 0; monthOffset++)
        {
            DateTime targetMonth = today.AddMonths(monthOffset);
            int year = targetMonth.Year;
            int month = targetMonth.Month;
            int variation = (monthOffset + 2) * 150;

            AddSeedTransaction(transactions, 45000m + (monthOffset == 0 ? 1500m : 0m),
                CreateSafeDate(year, month, 1, today), "Aylık maaş ödemesi", catMaas, accBanka);

            AddSeedTransaction(transactions, 6500m + variation * 2,
                CreateSafeDate(year, month, 14, today), "Danışmanlık / freelance proje geliri", catFreelance, accBanka);

            AddSeedTransaction(transactions, 1850m + variation,
                CreateSafeDate(year, month, 20, today), "Mevduat ve fon getirisi", catYatirim, accBirikim);

            AddSeedTransaction(transactions, 16500m,
                CreateSafeDate(year, month, 3, today), "Aylık ev kirası", catKira, accBanka);

            AddSeedTransaction(transactions, 2450m + variation,
                CreateSafeDate(year, month, 5, today), "Haftalık market alışverişi", catMarket, accKrediKarti);

            AddSeedTransaction(transactions, 1950m + variation,
                CreateSafeDate(year, month, 16, today), "Süpermarket ve temel gıda", catMarket, accKrediKarti);

            AddSeedTransaction(transactions, 1650m + (variation / 2),
                CreateSafeDate(year, month, 24, today), "Manav ve kasap alışverişi", catMarket, accNakit);

            AddSeedTransaction(transactions, 2100m + variation,
                CreateSafeDate(year, month, 10, today), "Elektrik, su ve doğalgaz faturaları", catFaturalar, accBanka);

            AddSeedTransaction(transactions, 750m,
                CreateSafeDate(year, month, 12, today), "İnternet ve telefon faturası", catFaturalar, accBanka);

            AddSeedTransaction(transactions, 1400m + (variation / 2),
                CreateSafeDate(year, month, 8, today), "Akaryakıt ve toplu taşıma yüklemesi", catUlasim, accKrediKarti);

            AddSeedTransaction(transactions, 1250m + variation,
                CreateSafeDate(year, month, 18, today), "Kafe ve dışarıda akşam yemeği", catYemeIcme, accKrediKarti);

            AddSeedTransaction(transactions, monthOffset == -1 ? 950m : 680m,
                CreateSafeDate(year, month, 22, today),
                monthOffset == -1 ? "Eczane ve sağlık kontrolü" : "Sinema ve hafta sonu etkinliği",
                monthOffset == -1 ? catSaglik : catEglence,
                accNakit);
        }

        context.Transactions.AddRange(transactions);

        // Mevcut ay için örnek bütçe limitleri
        List<Budget> budgets =
        [
            new Budget(catMarket.Id, today.Month, today.Year, 7500m),
            new Budget(catFaturalar.Id, today.Month, today.Year, 3500m),
            new Budget(catUlasim.Id, today.Month, today.Year, 2500m),
            new Budget(catYemeIcme.Id, today.Month, today.Year, 3000m),
            new Budget(catEglence.Id, today.Month, today.Year, 1500m)
        ];
        context.Budgets.AddRange(budgets);

        context.SaveChanges();
    }

    private static void AddSeedTransaction(
        List<Transaction> list,
        decimal amount,
        DateTime date,
        string description,
        Category category,
        Account account)
    {
        Transaction transaction = new(amount, date, description, category.Id, account.Id);
        list.Add(transaction);

        if (category.Type == CategoryType.Gelir)
        {
            account.Deposit(amount);
        }
        else
        {
            account.Withdraw(amount);
        }
    }

    private static DateTime CreateSafeDate(int year, int month, int desiredDay, DateTime today)
    {
        int maxDay = DateTime.DaysInMonth(year, month);
        int clampedDay = Math.Min(desiredDay, maxDay);

        if (year == today.Year && month == today.Month)
        {
            clampedDay = Math.Min(clampedDay, today.Day);
        }

        return new DateTime(year, month, clampedDay);
    }
}
