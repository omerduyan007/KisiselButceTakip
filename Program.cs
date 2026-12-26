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
            DevExpress.Skins.SkinManager.EnableFormSkins();
            DevExpress.LookAndFeel.UserLookAndFeel.Default.SetSkinStyle("WXI");
        }
        catch
        {
            try
            {
                DevExpress.LookAndFeel.UserLookAndFeel.Default.SetSkinStyle("Office 2019 Colorful");
            }
            catch
            {
                // Tema yüklenemezse varsayılan tema ile devam edilir.
            }
        }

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

        Application.Run(new MainForm());
    }
}
