using KisiselButceTakip.Data;
using KisiselButceTakip.Models;

namespace KisiselButceTakip.Services;

/// <summary>
/// Gelir ve gider kategorilerinin listeleme, ekleme, güncelleme ve silme işlemlerini yönetir.
/// </summary>
public class CategoryService
{
    public ServiceResult<List<Category>> GetAll()
    {
        try
        {
            using AppDbContext context = new();
            Repository<Category> repository = new(context);
            List<Category> categories = repository
                .GetAll()
                .OrderBy(c => c.Type)
                .ThenBy(c => c.Name)
                .ToList();

            return ServiceResult<List<Category>>.Ok(categories);
        }
        catch (Exception ex)
        {
            return ServiceResult<List<Category>>.Fail($"Kategoriler listelenirken bir hata oluştu: {ErrorMessages.Clean(ex)}");
        }
    }

    public ServiceResult Add(Category category)
    {
        try
        {
            if (category is null)
            {
                return ServiceResult.Fail("Kategori bilgisi boş olamaz.");
            }

            using AppDbContext context = new();
            Repository<Category> repository = new(context);

            Category entityToAdd = new(category.Name, category.Type);
            repository.Add(entityToAdd);

            return ServiceResult.Ok("Kategori başarıyla eklendi.");
        }
        catch (ArgumentException ex)
        {
            return ServiceResult.Fail(ErrorMessages.Clean(ex));
        }
        catch (Exception ex)
        {
            return ServiceResult.Fail($"Kategori eklenirken bir hata oluştu: {ErrorMessages.Clean(ex)}");
        }
    }

    public ServiceResult Update(Category category)
    {
        try
        {
            if (category is null || category.Id <= 0)
            {
                return ServiceResult.Fail("Güncellenecek kategori geçersiz.");
            }

            using AppDbContext context = new();
            if (!context.Categories.Any(c => c.Id == category.Id))
            {
                return ServiceResult.Fail("Güncellenecek kategori bulunamadı.");
            }

            Repository<Category> repository = new(context);
            Category entityToUpdate = new(category.Name, category.Type)
            {
                Id = category.Id
            };
            repository.Update(entityToUpdate);

            return ServiceResult.Ok("Kategori başarıyla güncellendi.");
        }
        catch (ArgumentException ex)
        {
            return ServiceResult.Fail(ErrorMessages.Clean(ex));
        }
        catch (Exception ex)
        {
            return ServiceResult.Fail($"Kategori güncellenirken bir hata oluştu: {ErrorMessages.Clean(ex)}");
        }
    }

    public ServiceResult Delete(int id)
    {
        try
        {
            if (id <= 0)
            {
                return ServiceResult.Fail("Geçerli bir kategori seçilmelidir.");
            }

            using AppDbContext context = new();
            Repository<Category> repository = new(context);

            if (repository.GetById(id) is null)
            {
                return ServiceResult.Fail("Silinecek kategori bulunamadı.");
            }

            if (context.Transactions.Any(t => t.CategoryId == id))
            {
                return ServiceResult.Fail("Bu kategoriye bağlı işlemler var. Önce ilgili işlemleri silin veya başka bir kategoriye taşıyın.");
            }

            repository.Delete(id);
            return ServiceResult.Ok("Kategori başarıyla silindi.");
        }
        catch (Exception ex)
        {
            return ServiceResult.Fail($"Kategori silinirken bir hata oluştu: {ErrorMessages.Clean(ex)}");
        }
    }
}
