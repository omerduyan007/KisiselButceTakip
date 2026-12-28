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
            IRepository<Category> repository = new Repository<Category>(context);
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
            IRepository<Category> repository = new Repository<Category>(context);

            Category entityToAdd = new(category.Name, category.Type);

            bool duplicateExists = repository
                .GetAll()
                .Any(c => c.Type == entityToAdd.Type &&
                          string.Equals(c.Name, entityToAdd.Name, StringComparison.OrdinalIgnoreCase));

            if (duplicateExists)
            {
                return ServiceResult.Fail("Bu ad ve türde bir kategori zaten mevcut.");
            }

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
            IRepository<Category> repository = new Repository<Category>(context);
            Category? existing = repository.GetById(category.Id);
            if (existing is null)
            {
                return ServiceResult.Fail("Güncellenecek kategori bulunamadı.");
            }

            Category entityToUpdate = new(category.Name, category.Type)
            {
                Id = category.Id
            };

            bool duplicateExists = repository
                .GetAll()
                .Any(c => c.Id != entityToUpdate.Id &&
                          c.Type == entityToUpdate.Type &&
                          string.Equals(c.Name, entityToUpdate.Name, StringComparison.OrdinalIgnoreCase));

            if (duplicateExists)
            {
                return ServiceResult.Fail("Bu ad ve türde başka bir kategori zaten mevcut.");
            }

            if (existing.Type != entityToUpdate.Type &&
                (context.Transactions.Any(t => t.CategoryId == category.Id) ||
                 context.Budgets.Any(b => b.CategoryId == category.Id)))
            {
                return ServiceResult.Fail("Bağlı işlemi veya bütçesi bulunan kategorinin türü değiştirilemez.");
            }

            existing.Name = entityToUpdate.Name;
            existing.Type = entityToUpdate.Type;
            repository.Update(existing);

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
            IRepository<Category> repository = new Repository<Category>(context);

            if (repository.GetById(id) is null)
            {
                return ServiceResult.Fail("Silinecek kategori bulunamadı.");
            }

            if (context.Transactions.Any(t => t.CategoryId == id))
            {
                return ServiceResult.Fail("Bu kategoriye bağlı işlemler var. Önce ilgili işlemleri silin veya başka bir kategoriye taşıyın.");
            }

            if (context.Budgets.Any(b => b.CategoryId == id))
            {
                return ServiceResult.Fail("Bu kategoriye bağlı bütçe limitleri var. Önce ilgili bütçe limitlerini silin.");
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
