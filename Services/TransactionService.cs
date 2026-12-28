using KisiselButceTakip.Data;
using KisiselButceTakip.Models;

namespace KisiselButceTakip.Services;

/// <summary>
/// Gelir ve gider işlemlerine ait iş kurallarını ve CRUD operasyonlarını yöneten servis sınıfıdır.
/// </summary>
public class TransactionService
{
    public ServiceResult<List<Transaction>> GetAll()
    {
        try
        {
            using AppDbContext context = new();
            TransactionRepository repository = new(context);
            List<Transaction> transactions = repository.GetAll();
            return ServiceResult<List<Transaction>>.Ok(transactions);
        }
        catch (Exception ex)
        {
            return ServiceResult<List<Transaction>>.Fail($"İşlemler listelenirken bir hata oluştu: {ErrorMessages.Clean(ex)}");
        }
    }

    public ServiceResult<List<Transaction>> GetByMonth(int year, int month)
    {
        try
        {
            using AppDbContext context = new();
            TransactionRepository repository = new(context);
            List<Transaction> transactions = repository.GetByMonth(year, month);
            return ServiceResult<List<Transaction>>.Ok(transactions);
        }
        catch (Exception ex)
        {
            return ServiceResult<List<Transaction>>.Fail($"Aylık işlemler listelenirken bir hata oluştu: {ErrorMessages.Clean(ex)}");
        }
    }

    public ServiceResult<Transaction?> GetById(int id)
    {
        try
        {
            using AppDbContext context = new();
            TransactionRepository repository = new(context);
            Transaction? transaction = repository.GetById(id);
            return ServiceResult<Transaction?>.Ok(transaction);
        }
        catch (Exception ex)
        {
            return ServiceResult<Transaction?>.Fail($"İşlem bilgisi alınırken bir hata oluştu: {ErrorMessages.Clean(ex)}");
        }
    }

    public ServiceResult Add(Transaction transaction)
    {
        try
        {
            if (transaction is null)
            {
                return ServiceResult.Fail("İşlem bilgisi boş olamaz.");
            }

            if (transaction.Date.Date > DateTime.Today)
            {
                return ServiceResult.Fail("İşlem tarihi gelecekte olamaz.");
            }

            using AppDbContext context = new();
            IRepository<Category> categoryRepository = new Repository<Category>(context);
            IRepository<Account> accountRepository = new Repository<Account>(context);

            if (categoryRepository.GetById(transaction.CategoryId) is null)
            {
                return ServiceResult.Fail("Seçilen kategori sistemde bulunamadı.");
            }

            if (accountRepository.GetById(transaction.AccountId) is null)
            {
                return ServiceResult.Fail("Seçilen hesap sistemde bulunamadı.");
            }

            Transaction entityToAdd = new(
                transaction.Amount,
                transaction.Date,
                transaction.Description,
                transaction.CategoryId,
                transaction.AccountId)
            {
                Category = null,
                Account = null
            };

            TransactionRepository transactionRepository = new(context);
            transactionRepository.Add(entityToAdd);

            return ServiceResult.Ok("İşlem başarıyla eklendi.");
        }
        catch (ArgumentException ex)
        {
            return ServiceResult.Fail(ErrorMessages.Clean(ex));
        }
        catch (Exception ex)
        {
            return ServiceResult.Fail($"İşlem eklenirken bir hata oluştu: {ErrorMessages.Clean(ex)}");
        }
    }

    public ServiceResult Update(Transaction transaction)
    {
        try
        {
            if (transaction is null)
            {
                return ServiceResult.Fail("İşlem bilgisi boş olamaz.");
            }

            if (transaction.Id <= 0)
            {
                return ServiceResult.Fail("Güncellenecek işlem kaydı geçersiz.");
            }

            if (transaction.Date.Date > DateTime.Today)
            {
                return ServiceResult.Fail("İşlem tarihi gelecekte olamaz.");
            }

            using AppDbContext context = new();
            TransactionRepository transactionRepository = new(context);
            IRepository<Category> categoryRepository = new Repository<Category>(context);
            IRepository<Account> accountRepository = new Repository<Account>(context);

            if (!context.Transactions.Any(t => t.Id == transaction.Id))
            {
                return ServiceResult.Fail("Güncellenecek işlem kaydı bulunamadı.");
            }

            if (categoryRepository.GetById(transaction.CategoryId) is null)
            {
                return ServiceResult.Fail("Seçilen kategori sistemde bulunamadı.");
            }

            if (accountRepository.GetById(transaction.AccountId) is null)
            {
                return ServiceResult.Fail("Seçilen hesap sistemde bulunamadı.");
            }

            Transaction entityToUpdate = new(
                transaction.Amount,
                transaction.Date,
                transaction.Description,
                transaction.CategoryId,
                transaction.AccountId)
            {
                Id = transaction.Id,
                Category = null,
                Account = null
            };

            transactionRepository.Update(entityToUpdate);

            return ServiceResult.Ok("İşlem başarıyla güncellendi.");
        }
        catch (ArgumentException ex)
        {
            return ServiceResult.Fail(ErrorMessages.Clean(ex));
        }
        catch (Exception ex)
        {
            return ServiceResult.Fail($"İşlem güncellenirken bir hata oluştu: {ErrorMessages.Clean(ex)}");
        }
    }

    public ServiceResult Delete(int id)
    {
        try
        {
            if (id <= 0)
            {
                return ServiceResult.Fail("Geçerli bir işlem seçilmelidir.");
            }

            using AppDbContext context = new();
            TransactionRepository repository = new(context);

            if (repository.GetById(id) is null)
            {
                return ServiceResult.Fail("Silinecek işlem kaydı bulunamadı.");
            }

            repository.Delete(id);
            return ServiceResult.Ok("İşlem başarıyla silindi.");
        }
        catch (Exception ex)
        {
            return ServiceResult.Fail($"İşlem silinirken bir hata oluştu: {ErrorMessages.Clean(ex)}");
        }
    }
}
