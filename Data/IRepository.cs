using KisiselButceTakip.Models;

namespace KisiselButceTakip.Data;

/// <summary>
/// Tüm varlık sınıfları için temel CRUD işlemlerini tanımlayan generic depo arayüzüdür.
/// </summary>
public interface IRepository<T> where T : BaseEntity
{
    List<T> GetAll();

    T? GetById(int id);

    void Add(T entity);

    void Update(T entity);

    void Delete(int id);
}
