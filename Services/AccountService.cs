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
            Repository<Account> repository = new(context);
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
            Repository<Account> repository = new(context);

            Account entityToAdd = new(account.Name, account.Balance);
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
            if (!context.Accounts.Any(a => a.Id == account.Id))
            {
                return ServiceResult.Fail("Güncellenecek hesap bulunamadı.");
            }

            Repository<Account> repository = new(context);
            Account entityToUpdate = new(account.Name, account.Balance)
            {
                Id = account.Id
            };
            repository.Update(entityToUpdate);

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
            Repository<Account> repository = new(context);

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
