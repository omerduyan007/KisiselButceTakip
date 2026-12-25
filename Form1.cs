using DevExpress.XtraGrid;

namespace KisiselButceTakip;

public partial class Form1 : Form
{
    public Form1()
    {
        InitializeComponent();
        Text = "DevExpress Testi";
        var grid = new GridControl { Dock = DockStyle.Fill };
        grid.DataSource = new[]
        {
            new { Ad = "Market", Tutar = 250m },
            new { Ad = "Fatura", Tutar = 400m }
        };
        Controls.Add(grid);
    }
}