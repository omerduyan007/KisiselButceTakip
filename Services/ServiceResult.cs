namespace KisiselButceTakip.Services;

/// <summary>
/// Servis katmanı işlemlerinin başarı durumunu ve kullanıcıya gösterilecek mesajı kapsüller.
/// </summary>
public class ServiceResult
{
    public bool Success { get; protected set; }

    public string Message { get; protected set; } = string.Empty;

    protected ServiceResult(bool success, string message)
    {
        Success = success;
        Message = message;
    }

    public static ServiceResult Ok(string message = "İşlem başarıyla tamamlandı.") => new(true, message);

    public static ServiceResult Fail(string message) => new(false, message);
}

/// <summary>
/// Veri döndüren servis işlemleri için generic sonuç sınıfıdır.
/// </summary>
public class ServiceResult<T> : ServiceResult
{
    public T? Data { get; private set; }

    private ServiceResult(bool success, string message, T? data)
        : base(success, message)
    {
        Data = data;
    }

    public static ServiceResult<T> Ok(T data, string message = "") => new(true, message, data);

    public new static ServiceResult<T> Fail(string message) => new(false, message, default);
}
