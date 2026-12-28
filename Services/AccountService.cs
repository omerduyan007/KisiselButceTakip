using KisiselButceTakip.Data;
using KisiselButceTakip.Models;

namespace KisiselButceTakip.Services;

/// <summary>
/// Finansal hesapların listeleme, ekleme, güncelleme ve silme işlemlerini yönetir.
/// </summary>
public class AccountService
{
    public ServiceResult<List<Account>> GetAll()
    {
        try
        {
            using AppDbContext context = new();
            IRepository<Account> repository = new Repository<Account>(context);
            List<Account> accounts = repository
                .GetAll()
                .OrderBy(a => a.Name)
                .ToList();

            return ServiceResult<List<Account>>.Ok(accounts);
        }
        catch (Exception ex)
        {
            return ServiceResult<List<Account>>.Fail($"Hesaplar listelenirken bir hata oluştu: {ErrorMessages.Clean(ex)}");
        }
    }

    public ServiceResult Add(Account account)
    {
        try
        {
            if (account is null)
            {
                return ServiceResult.Fail("Hesap bilgisi boş olamaz.");
            }

            using AppDbContext context = new();
            IRepository<Account> repository = new Repository<Account>(context);

            Account entityToAdd = new(account.Name, account.Balance);

            bool duplicateExists = repository
                .GetAll()
                .Any(a => string.Equals(a.Name, entityToAdd.Name, StringComparison.OrdinalIgnoreCase));

            if (duplicateExists)
            {
                return ServiceResult.Fail("Bu adda bir hesap zaten mevcut.");
            }

            repository.Add(entityToAdd);

            return ServiceResult.Ok("Hesap başarıyla eklendi.");
        }
        catch (ArgumentException ex)
        {
            return ServiceResult.Fail(ErrorMessages.Clean(ex));
        }
        catch (Exception ex)
        {
            return ServiceResult.Fail($"Hesap eklenirken bir hata oluştu: {ErrorMessages.Clean(ex)}");
        }
    }

    public ServiceResult Update(Account account)
    {
        try
        {
            if (account is null || account.Id <= 0)
            {
                return ServiceResult.Fail("Güncellenecek hesap geçersiz.");
            }

            using AppDbContext context = new();
            IRepository<Account> repository = new Repository<Account>(context);
            Account? existing = repository.GetById(account.Id);
            if (existing is null)
            {
                return ServiceResult.Fail("Güncellenecek hesap bulunamadı.");
            }

            Account entityToUpdate = new(account.Name, account.Balance)
            {
                Id = account.Id
            };

            bool duplicateExists = repository
                .GetAll()
                .Any(a => a.Id != entityToUpdate.Id &&
                          string.Equals(a.Name, entityToUpdate.Name, StringComparison.OrdinalIgnoreCase));

            if (duplicateExists)
            {
                return ServiceResult.Fail("Bu adda başka bir hesap zaten mevcut.");
            }

            existing.Name = entityToUpdate.Name;
            existing.Balance = entityToUpdate.Balance;
            repository.Update(existing);

            return ServiceResult.Ok("Hesap başarıyla güncellendi.");
        }
        catch (ArgumentException ex)
        {
            return ServiceResult.Fail(ErrorMessages.Clean(ex));
        }
        catch (Exception ex)
        {
            return ServiceResult.Fail($"Hesap güncellenirken bir hata oluştu: {ErrorMessages.Clean(ex)}");
        }
    }

    public ServiceResult Delete(int id)
    {
        try
        {
            if (id <= 0)
            {
                return ServiceResult.Fail("Geçerli bir hesap seçilmelidir.");
            }

            using AppDbContext context = new();
            IRepository<Account> repository = new Repository<Account>(context);

            if (repository.GetById(id) is null)
            {
                return ServiceResult.Fail("Silinecek hesap bulunamadı.");
            }

            if (context.Transactions.Any(t => t.AccountId == id))
            {
                return ServiceResult.Fail("Bu hesaba bağlı işlemler var. Önce ilgili işlemleri silin veya başka bir hesaba taşıyın.");
            }

            repository.Delete(id);
            return ServiceResult.Ok("Hesap başarıyla silindi.");
        }
        catch (Exception ex)
        {
            return ServiceResult.Fail($"Hesap silinirken bir hata oluştu: {ErrorMessages.Clean(ex)}");
        }
    }
}
