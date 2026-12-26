namespace KisiselButceTakip.Services;

/// <summary>
/// Hata mesajlarından .NET tarafından eklenen teknik parametre eklerini temizleyerek kullanıcıya uygun hale getirir.
/// </summary>
public static class ErrorMessages
{
    public static string Clean(Exception ex)
    {
        if (ex is null || string.IsNullOrWhiteSpace(ex.Message))
        {
            return "Beklenmeyen bir hata oluştu.";
        }

        string message = ex.Message;
        int paramIndex = message.IndexOf(" (Parameter ", StringComparison.Ordinal);
        if (paramIndex >= 0)
        {
            message = message[..paramIndex];
        }

        return message.Trim();
    }
}
