using KisiselButceTakip.Data;
using KisiselButceTakip.Forms;

namespace KisiselButceTakip;

/// <summary>
/// Uygulamanın giriş noktasını yönetir, veritabanını başlatır ve ana işlem formunu açar.
/// </summary>
static class Program
{
    [STAThread]
    static void Main()
    {
        ApplicationConfiguration.Initialize();

        try
        {
            using AppDbContext context = new();
            DbInitializer.Initialize(context);
        }
        catch (Exception ex)
        {
            MessageBox.Show(
                $"Veritabanı başlatılırken bir hata oluştu:\n{ex.Message}",
                "Başlatma Hatası",
                MessageBoxButtons.OK,
                MessageBoxIcon.Error);
            return;
        }

        Application.Run(new TransactionForm());
    }
}
