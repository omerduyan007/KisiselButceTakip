using System.Net.Http;
using System.Text;
using System.Text.Json;

namespace KisiselButceTakip.Services;

/// <summary>
/// Google Gemini REST API üzerinden özet finansal verilerle kişisel tasarruf önerisi üreten danışmandır.
/// </summary>
public class GeminiAdvisor : IAdvisor
{
    private const string DefaultModel = "gemini-3.5-flash-lite";

    private static readonly HttpClient _httpClient = new()
    {
        Timeout = TimeSpan.FromSeconds(25)
    };

    public string Name => "Gemini";

    public async Task<string> GetAdviceAsync(MonthlySummary summary)
    {
        ArgumentNullException.ThrowIfNull(summary);

        string? apiKey = GetEnvValue("GEMINI_API_KEY");
        if (string.IsNullOrWhiteSpace(apiKey))
        {
            throw new AdvisorUnavailableException("GEMINI_API_KEY ortam değişkeni tanımlı değil.");
        }

        string? envModel = GetEnvValue("GEMINI_MODEL");
        string model = string.IsNullOrWhiteSpace(envModel) ? DefaultModel : envModel.Trim();

        string prompt = BuildPrompt(summary);
        string endpoint = $"https://generativelanguage.googleapis.com/v1beta/models/{Uri.EscapeDataString(model)}:generateContent";

        var payload = new
        {
            contents = new[]
            {
                new
                {
                    parts = new[]
                    {
                        new { text = prompt }
                    }
                }
            }
        };

        string jsonBody = JsonSerializer.Serialize(payload);

        using HttpRequestMessage request = new(HttpMethod.Post, endpoint)
        {
            Content = new StringContent(jsonBody, Encoding.UTF8, "application/json")
        };
        request.Headers.Add("x-goog-api-key", apiKey.Trim());

        HttpResponseMessage response;
        try
        {
            response = await _httpClient.SendAsync(request).ConfigureAwait(false);
        }
        catch (TaskCanceledException ex)
        {
            throw new AdvisorUnavailableException("Gemini servisi zaman aşımına uğradı.", ex);
        }
        catch (HttpRequestException ex)
        {
            throw new AdvisorUnavailableException("Gemini servisine bağlanılamadı.", ex);
        }

        using (response)
        {
            string responseContent = await response.Content.ReadAsStringAsync().ConfigureAwait(false);

            if (!response.IsSuccessStatusCode)
            {
                string? apiError = ExtractErrorMessage(responseContent);
                string detail = string.IsNullOrWhiteSpace(apiError)
                    ? $"HTTP {(int)response.StatusCode}"
                    : $"HTTP {(int)response.StatusCode} - {apiError}";
                throw new AdvisorUnavailableException($"Gemini servisi başarısız yanıt döndürdü ({detail}).");
            }

            string? text = ExtractTextFromResponse(responseContent);

            if (string.IsNullOrWhiteSpace(text))
            {
                throw new AdvisorUnavailableException("Gemini servisinden boş yanıt alındı.");
            }

            return text.Trim();
        }
    }

    private static string? GetEnvValue(string variableName)
    {
        string? value = Environment.GetEnvironmentVariable(variableName, EnvironmentVariableTarget.Process);
        if (!string.IsNullOrWhiteSpace(value))
        {
            return value;
        }

        return Environment.GetEnvironmentVariable(variableName, EnvironmentVariableTarget.User);
    }

    private static string BuildPrompt(MonthlySummary summary)
    {
        // Güvenlik: Yalnızca toplu finansal özet gönderilir; işlem açıklamaları veya kişisel metinler dahil edilmez.
        StringBuilder sb = new();
        sb.AppendLine("Sen deneyimli bir kişisel finans danışmanısın.");
        sb.AppendLine($"Aşağıda {summary.Month:D2}/{summary.Year} dönemine ait aylık bütçe özeti yer alıyor:");
        sb.AppendLine($"- Toplam Gelir: {summary.TotalIncome:N2} TL");
        sb.AppendLine($"- Toplam Gider: {summary.TotalExpense:N2} TL");

        if (summary.ExpenseByCategory.Count > 0)
        {
            sb.AppendLine("- Kategori Bazlı Harcamalar:");
            foreach (KeyValuePair<string, decimal> item in summary.ExpenseByCategory)
            {
                sb.AppendLine($"  * {item.Key}: {item.Value:N2} TL");
            }
        }
        else
        {
            sb.AppendLine("- Kategori Bazlı Harcamalar: Kayıt yok");
        }

        if (summary.Budgets.Count > 0)
        {
            sb.AppendLine("- Bütçe Durumları:");
            foreach (BudgetSummary budget in summary.Budgets)
            {
                sb.AppendLine($"  * {budget.CategoryName}: Limit {budget.MonthlyLimit:N2} TL, Harcanan {budget.SpentAmount:N2} TL, Durum: {budget.Status}");
            }
        }

        sb.AppendLine();
        sb.AppendLine("Kira, fatura gibi sabit giderlerin azaltılmasını önerme; değişken giderlere odaklan.");
        sb.AppendLine("Bu verilere göre Türkçe olarak en fazla 5 kısa madde halinde somut tasarruf önerisi yaz. Giriş veya kapanış paragrafı ekleme, sadece maddeleri ver.");

        return sb.ToString();
    }

    private static string? ExtractTextFromResponse(string json)
    {
        try
        {
            using JsonDocument doc = JsonDocument.Parse(json);
            if (!doc.RootElement.TryGetProperty("candidates", out JsonElement candidates) ||
                candidates.ValueKind != JsonValueKind.Array ||
                candidates.GetArrayLength() == 0)
            {
                return null;
            }

            JsonElement firstCandidate = candidates[0];
            if (!firstCandidate.TryGetProperty("content", out JsonElement content) ||
                !content.TryGetProperty("parts", out JsonElement parts) ||
                parts.ValueKind != JsonValueKind.Array ||
                parts.GetArrayLength() == 0)
            {
                return null;
            }

            StringBuilder textBuilder = new();
            foreach (JsonElement part in parts.EnumerateArray())
            {
                if (part.TryGetProperty("thought", out JsonElement thoughtElement) &&
                    thoughtElement.ValueKind == JsonValueKind.True)
                {
                    continue;
                }

                if (part.TryGetProperty("text", out JsonElement textElement))
                {
                    string? partText = textElement.GetString();
                    if (!string.IsNullOrWhiteSpace(partText))
                    {
                        if (textBuilder.Length > 0)
                        {
                            textBuilder.AppendLine();
                        }

                        textBuilder.Append(partText.Trim());
                    }
                }
            }

            return textBuilder.Length > 0 ? textBuilder.ToString() : null;
        }
        catch (JsonException ex)
        {
            throw new AdvisorUnavailableException("Gemini yanıtı ayrıştırılamadı.", ex);
        }
    }

    private static string? ExtractErrorMessage(string json)
    {
        if (string.IsNullOrWhiteSpace(json))
        {
            return null;
        }

        try
        {
            using JsonDocument doc = JsonDocument.Parse(json);
            if (doc.RootElement.TryGetProperty("error", out JsonElement errorObj) &&
                errorObj.TryGetProperty("message", out JsonElement messageElement))
            {
                return messageElement.GetString();
            }
        }
        catch (JsonException)
        {
            // Hata gövdesi JSON değilse yoksayılır.
        }

        return null;
    }
}
