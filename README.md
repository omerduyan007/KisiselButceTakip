# Kişisel Bütçe ve Harcama Takip Sistemi

Gelir ve giderlerin kategori ve hesap bazında takip edildiği, aylık bütçe limitlerinin izlendiği ve yapay zeka destekli tasarruf önerisi üreten bir **Windows Forms masaüstü uygulamasıdır.**
Nesne Tabanlı Programlama dersi dönem projesi olarak geliştirilmiştir.

## Özellikler

- **İşlemler:** Gelir/gider ekleme, listeleme, düzenleme, silme (tarih, kategori, hesap, açıklama, tutar)
- **Kategoriler ve hesaplar:** Yönetim ekranları; işlemi olan kategori ya da hesap silinemez
- **Aylık bütçe:** Kategori bazlı limit, harcanan ve kalan tutar; kullanım oranına göre renkli durum (Normal / Uyarı %80 üstü / Aşıldı %100 üstü)
- **Ana pencere:** Seçili ay için toplam gelir, toplam gider ve net bakiye özeti
- **Yapay zeka önerisi:** Aylık harcama özetinden Türkçe tasarruf önerisi üretir
  - Önce Google Gemini API'si denenir
  - Anahtar yoksa, internet yoksa ya da API hata verirse **kural tabanlı yedek** devreye girer; uygulama bu durumda da çalışır
  - Üretilen öneriler veritabanına kaydedilir ve geçmiş listesinde görülür
- **Girdi doğrulama:** Model katmanında doğrulama, kullanıcıya anlamlı hata mesajları

## Kullanılan Teknolojiler

| Alan | Teknoloji |
|---|---|
| Dil ve ortam | C#, .NET 8, Visual Studio 2026, Windows Forms |
| Arayüz | DevExpress WinForms (GridControl, XtraEditors) |
| Veritabanı | SQLite + Entity Framework Core 8 |
| Yapay zeka | Google Gemini API (HttpClient ile REST) + kural tabanlı yedek |
| Sürüm kontrolü | Git ve GitHub |

NuGet paketleri: `DevExpress.Win.Grid 26.1.6`, `DevExpress.Win.Charts 26.1.6`, `Microsoft.EntityFrameworkCore.Sqlite 8.0.11`

## Mimari

Katmanlı yapı: **Arayüz → Servisler (iş mantığı) → Veri erişimi → Modeller**

```
KisiselButceTakip/
├── Models/      Varlık sınıfları ve doğrulama (BaseEntity, Category, Account, Transaction, Budget, AiAdvice)
├── Data/        AppDbContext, IRepository<T>, Repository<T>, TransactionRepository, BudgetRepository, DbInitializer
├── Services/    TransactionService, BudgetService, CategoryService, AccountService,
│                AdviceService, IAdvisor, GeminiAdvisor, RuleBasedAdvisor, ServiceResult
├── Forms/       MainForm, TransactionForm, CategoryForm, AccountForm, BudgetForm, AiAdviceForm (+ düzenleme pencereleri)
└── Program.cs
```

### Kullanılan OOP kavramları

| Kavram | Nerede |
|---|---|
| Soyut sınıf ve kalıtım | `BaseEntity` ve ondan türeyen tüm modeller; `Repository<T>` ve ondan türeyen `TransactionRepository`, `BudgetRepository` |
| Kapsülleme | Modellerde private alanlar ve doğrulamalı property'ler |
| Arayüz | `IRepository<T>`, `IAdvisor` |
| Generic yapılar | `Repository<T>`, `ServiceResult<T>` |
| Çok biçimlilik | `IAdvisor` gerçeklemeleri (`GeminiAdvisor`, `RuleBasedAdvisor`); repository'lerde `override` |
| Koleksiyonlar | `List<T>`, `Dictionary<int, decimal>` (kategori bazlı toplamlar) |
| İstisna yönetimi | Servislerde try/catch, `AdvisorUnavailableException` gibi özel istisnalar |

## Veritabanı Tasarımı

```mermaid
erDiagram
    CATEGORY ||--o{ TRANSACTION : "içerir"
    ACCOUNT  ||--o{ TRANSACTION : "içerir"
    CATEGORY ||--o{ BUDGET : "limiti"
    CATEGORY { int Id PK  string Name  string Type }
    ACCOUNT  { int Id PK  string Name  decimal Balance }
    TRANSACTION { int Id PK  decimal Amount  date Date  string Description  int CategoryId FK  int AccountId FK }
    BUDGET { int Id PK  int CategoryId FK  int Month  int Year  decimal MonthlyLimit }
    AIADVICE { int Id PK  datetime CreatedAt  int Month  int Year  string Text  string Source }
```

Veritabanı dosyası ilk açılışta `%LOCALAPPDATA%\KisiselButceTakip\kisisel_butce.db` yolunda oluşturulur ve örnek verilerle (kategoriler, hesaplar, son 3 aya ait işlemler, bütçeler) doldurulur. Dosya repoya dahil değildir.

## Kurulum ve Çalıştırma

**Gereksinimler:** Windows, Visual Studio 2026 (".NET masaüstü geliştirme" iş yükü) veya .NET 8 SDK. NuGet paketleri ilk derlemede otomatik indirilir (internet gerekir).

```
git clone https://github.com/omerduyan007/KisiselButceTakip.git
cd KisiselButceTakip
dotnet run
```

Ya da Visual Studio'da projeyi açıp **F5** ile çalıştırın.

> DevExpress paketleri 30 günlük deneme sürümüyle gelir; deneme süresi sonunda arayüzde deneme (trial) filigranı görünür.

### Yapay zeka (isteğe bağlı)

Gemini'yi kullanmak için API anahtarını **ortam değişkeni** olarak tanımlayın. Anahtar kodda ya da repoda tutulmaz.

```
setx GEMINI_API_KEY "anahtarınız"
setx GEMINI_MODEL "model-adı"      (isteğe bağlı)
```

Komuttan sonra terminali ve uygulamayı yeniden başlatın. Anahtar tanımlı değilse uygulama kural tabanlı öneriyle çalışmaya devam eder; öneri ekranında kaynağın hangisi olduğu yazar.

Dış servise yalnızca toplam gelir/gider, kategori bazlı harcama toplamları ve bütçe durumları gönderilir; işlem açıklamaları gönderilmez.

## Ekran Görüntüleri

_Eklenecek._

## Yapay Zeka Araçları Hakkında Not

Kodun geliştirilmesinde yapay zeka destekli araçlar (Antigravity ve Claude) kullanılmıştır. Uygulamanın yapay zeka özelliği ise yukarıda anlatılan Gemini entegrasyonu ve kural tabanlı yedek sağlayıcıdır.

## Geliştirici

Ömer Duyan — Nesne Tabanlı Programlama dersi dönem projesi
