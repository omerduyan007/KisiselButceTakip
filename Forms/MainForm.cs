using DevExpress.Utils;
using DevExpress.XtraCharts;
using DevExpress.XtraEditors;
using DevExpress.XtraEditors.Controls;
using KisiselButceTakip.Models;
using KisiselButceTakip.Services;
using ChartSeries = DevExpress.XtraCharts.Series;
using Padding = System.Windows.Forms.Padding;
using Transaction = KisiselButceTakip.Models.Transaction;

namespace KisiselButceTakip.Forms;

/// <summary>
/// Seçili aya ait gelir, gider ve net bakiye özet kartlarını gösteren ve yönetim formlarına erişim sağlayan ana penceredir.
/// </summary>
public class MainForm : XtraForm
{
    private readonly TransactionService _transactionService = new();

    private ComboBoxEdit _cmbMonth = null!;
    private SpinEdit _spYear = null!;
    private LabelControl _lblIncomeValue = null!;
    private LabelControl _lblExpenseValue = null!;
    private LabelControl _lblNetValue = null!;
    private ChartControl _expenseChart = null!;
    private ChartSeries _expenseSeries = null!;

    private bool _isInitializing = true;

    public MainForm()
    {
        InitializeLayout();
        _isInitializing = false;
        RefreshSummaryCards();
    }

    private void InitializeLayout()
    {
        Text = "Kişisel Bütçe Takip";
        StartPosition = FormStartPosition.CenterScreen;
        MinimumSize = new Size(920, 600);
        ClientSize = new Size(1060, 660);

        // Üst tam genişlik koyu mavi başlık paneli
        PanelControl headerPanel = new()
        {
            Dock = DockStyle.Top,
            Height = 64,
            BorderStyle = BorderStyles.NoBorder,
            Padding = new Padding(20, 0, 20, 0)
        };
        headerPanel.Appearance.BackColor = Color.FromArgb(24, 58, 108);
        headerPanel.Appearance.Options.UseBackColor = true;

        LabelControl lblHeader = new()
        {
            Text = "Kişisel Bütçe Takip",
            Dock = DockStyle.Fill,
            AutoSizeMode = LabelAutoSizeMode.None
        };
        lblHeader.Appearance.Font = new Font("Segoe UI", 18f, FontStyle.Bold);
        lblHeader.Appearance.ForeColor = Color.White;
        lblHeader.Appearance.TextOptions.VAlignment = VertAlignment.Center;
        lblHeader.Appearance.Options.UseFont = true;
        lblHeader.Appearance.Options.UseForeColor = true;
        headerPanel.Controls.Add(lblHeader);

        TableLayoutPanel root = new()
        {
            Dock = DockStyle.Fill,
            ColumnCount = 1,
            RowCount = 3,
            Padding = new Padding(20)
        };
        root.RowStyles.Add(new RowStyle(SizeType.Absolute, 52));
        root.RowStyles.Add(new RowStyle(SizeType.Absolute, 145));
        root.RowStyles.Add(new RowStyle(SizeType.Percent, 100));

        // Üst dönem seçimi
        PanelControl filterPanel = new()
        {
            Dock = DockStyle.Fill,
            BorderStyle = BorderStyles.NoBorder
        };

        LabelControl lblPeriod = new()
        {
            Text = "Dönem:",
            Location = new Point(4, 15),
            AutoSizeMode = LabelAutoSizeMode.Default
        };
        lblPeriod.Appearance.Font = new Font("Segoe UI", 10f, FontStyle.Bold);

        _cmbMonth = new ComboBoxEdit
        {
            Location = new Point(70, 12),
            Width = 140
        };
        _cmbMonth.Properties.TextEditStyle = TextEditStyles.DisableTextEditor;
        _cmbMonth.Properties.Items.AddRange(new object[]
        {
            "Ocak",
            "Şubat",
            "Mart",
            "Nisan",
            "Mayıs",
            "Haziran",
            "Temmuz",
            "Ağustos",
            "Eylül",
            "Ekim",
            "Kasım",
            "Aralık"
        });
        _cmbMonth.SelectedIndex = DateTime.Today.Month - 1;
        _cmbMonth.SelectedIndexChanged += FilterChanged;

        _spYear = new SpinEdit
        {
            Location = new Point(220, 12),
            Width = 90
        };
        _spYear.Properties.MinValue = 2000;
        _spYear.Properties.MaxValue = 2100;
        _spYear.Properties.IsFloatValue = false;
        _spYear.Value = DateTime.Today.Year;
        _spYear.EditValueChanged += FilterChanged;

        filterPanel.Controls.AddRange(new Control[] { lblPeriod, _cmbMonth, _spYear });

        // Özet kartları
        TableLayoutPanel cardsPanel = new()
        {
            Dock = DockStyle.Fill,
            ColumnCount = 3,
            RowCount = 1,
            Padding = new Padding(0, 8, 0, 12)
        };
        cardsPanel.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 33.33f));
        cardsPanel.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 33.33f));
        cardsPanel.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 33.34f));

        cardsPanel.Controls.Add(
            CreateSummaryCard("Toplam Gelir", Color.FromArgb(223, 245, 225), Color.FromArgb(27, 94, 32), out _lblIncomeValue),
            0, 0);
        cardsPanel.Controls.Add(
            CreateSummaryCard("Toplam Gider", Color.FromArgb(253, 224, 224), Color.FromArgb(155, 28, 28), out _lblExpenseValue),
            1, 0);
        cardsPanel.Controls.Add(
            CreateSummaryCard("Net Bakiye", Color.FromArgb(227, 242, 253), Color.FromArgb(13, 71, 161), out _lblNetValue),
            2, 0);

        // Alt bölüm: solda 5 yönetim butonu, sağda kategoriye göre harcama halka grafiği
        TableLayoutPanel bottomContent = new()
        {
            Dock = DockStyle.Fill,
            ColumnCount = 2,
            RowCount = 1,
            Padding = new Padding(0, 10, 0, 0)
        };
        bottomContent.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 48f));
        bottomContent.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 52f));

        // 5 büyük navigasyon butonu
        TableLayoutPanel buttonsPanel = new()
        {
            Dock = DockStyle.Fill,
            ColumnCount = 2,
            RowCount = 3
        };
        buttonsPanel.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50f));
        buttonsPanel.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50f));
        buttonsPanel.RowStyles.Add(new RowStyle(SizeType.Percent, 33.33f));
        buttonsPanel.RowStyles.Add(new RowStyle(SizeType.Percent, 33.33f));
        buttonsPanel.RowStyles.Add(new RowStyle(SizeType.Percent, 33.34f));

        SimpleButton btnTransactions = CreateMenuButton("İşlemler", Color.FromArgb(30, 111, 217), (_, _) => OpenDialogForm(() => new TransactionForm()));
        SimpleButton btnCategories = CreateMenuButton("Kategoriler", Color.FromArgb(46, 139, 87), (_, _) => OpenDialogForm(() => new CategoryForm()));
        SimpleButton btnAccounts = CreateMenuButton("Hesaplar", Color.FromArgb(111, 66, 193), (_, _) => OpenDialogForm(() => new AccountForm()));
        SimpleButton btnBudgets = CreateMenuButton("Bütçeler", Color.FromArgb(13, 148, 136), (_, _) => OpenDialogForm(() => new BudgetForm()));
        SimpleButton btnAiAdvice = CreateMenuButton("Yapay Zeka Önerisi", Color.FromArgb(240, 138, 36), (_, _) => OpenDialogForm(() => new AiAdviceForm()));

        buttonsPanel.Controls.Add(btnTransactions, 0, 0);
        buttonsPanel.Controls.Add(btnCategories, 1, 0);
        buttonsPanel.Controls.Add(btnAccounts, 0, 1);
        buttonsPanel.Controls.Add(btnBudgets, 1, 1);
        buttonsPanel.Controls.Add(btnAiAdvice, 0, 2);
        buttonsPanel.SetColumnSpan(btnAiAdvice, 2);

        _expenseChart = CreateExpenseChart();

        bottomContent.Controls.Add(buttonsPanel, 0, 0);
        bottomContent.Controls.Add(_expenseChart, 1, 0);

        root.Controls.Add(filterPanel, 0, 0);
        root.Controls.Add(cardsPanel, 0, 1);
        root.Controls.Add(bottomContent, 0, 2);

        Controls.Add(root);
        Controls.Add(headerPanel);
    }

    private ChartControl CreateExpenseChart()
    {
        ChartControl chart = new()
        {
            Dock = DockStyle.Fill,
            Margin = new Padding(10, 8, 6, 8)
        };

        chart.Titles.Add(new ChartTitle
        {
            Text = "Kategoriye Göre Harcama",
            Font = new Font("Segoe UI", 11.5f, FontStyle.Bold)
        });

        chart.Legend.Visibility = DefaultBoolean.True;

        _expenseSeries = new ChartSeries("Kategoriye Göre Harcama", ViewType.Doughnut)
        {
            LabelsVisibility = DefaultBoolean.True,
            LegendTextPattern = "{A}"
        };
        _expenseSeries.Label.TextPattern = "{A}: {VP:p1}";

        chart.Series.Add(_expenseSeries);
        return chart;
    }

    private static PanelControl CreateSummaryCard(string title, Color backColor, Color accentColor, out LabelControl valueLabel)
    {
        PanelControl card = new()
        {
            Dock = DockStyle.Fill,
            Margin = new Padding(6),
            Padding = new Padding(16)
        };
        card.Appearance.BackColor = backColor;
        card.Appearance.Options.UseBackColor = true;

        LabelControl lblTitle = new()
        {
            Text = title,
            Dock = DockStyle.Top,
            Height = 28,
            AutoSizeMode = LabelAutoSizeMode.None
        };
        lblTitle.Appearance.Font = new Font("Segoe UI", 10.5f, FontStyle.Bold);
        lblTitle.Appearance.ForeColor = accentColor;
        lblTitle.Appearance.Options.UseFont = true;
        lblTitle.Appearance.Options.UseForeColor = true;

        valueLabel = new LabelControl
        {
            Text = "0,00 TL",
            Dock = DockStyle.Fill,
            AutoSizeMode = LabelAutoSizeMode.None
        };
        valueLabel.Appearance.Font = new Font("Segoe UI", 20f, FontStyle.Bold);
        valueLabel.Appearance.ForeColor = accentColor;
        valueLabel.Appearance.TextOptions.VAlignment = VertAlignment.Center;
        valueLabel.Appearance.Options.UseFont = true;
        valueLabel.Appearance.Options.UseForeColor = true;

        card.Controls.Add(valueLabel);
        card.Controls.Add(lblTitle);

        return card;
    }

    private static SimpleButton CreateMenuButton(string text, Color backColor, EventHandler onClick)
    {
        SimpleButton button = new()
        {
            Text = text,
            Dock = DockStyle.Fill,
            Margin = new Padding(8)
        };
        button.Appearance.BackColor = backColor;
        button.Appearance.ForeColor = Color.White;
        button.Appearance.Font = new Font("Segoe UI", 13.5f, FontStyle.Bold);
        button.Appearance.Options.UseBackColor = true;
        button.Appearance.Options.UseForeColor = true;
        button.Appearance.Options.UseFont = true;
        button.Click += onClick;
        return button;
    }

    private void FilterChanged(object? sender, EventArgs e)
    {
        if (_isInitializing)
        {
            return;
        }

        RefreshSummaryCards();
    }

    private void OpenDialogForm(Func<XtraForm> formFactory)
    {
        using XtraForm form = formFactory();
        form.ShowDialog(this);
        RefreshSummaryCards();
    }

    private void RefreshSummaryCards()
    {
        int year = Convert.ToInt32(_spYear.Value);
        int month = _cmbMonth.SelectedIndex + 1;

        ServiceResult<List<Transaction>> result = _transactionService.GetByMonth(year, month);
        if (!result.Success)
        {
            MessageBox.Show(result.Message, "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
            return;
        }

        List<Transaction> transactions = result.Data ?? [];

        // SQLite decimal kısıtı nedeniyle toplamlar bellekte hesaplanır.
        decimal totalIncome = transactions
            .Where(t => t.Category?.Type == CategoryType.Gelir)
            .Sum(t => t.Amount);

        decimal totalExpense = transactions
            .Where(t => t.Category?.Type == CategoryType.Gider)
            .Sum(t => t.Amount);

        decimal netBalance = totalIncome - totalExpense;

        _lblIncomeValue.Text = $"{totalIncome:N2} TL";
        _lblExpenseValue.Text = $"{totalExpense:N2} TL";
        _lblNetValue.Text = $"{netBalance:N2} TL";
        _lblNetValue.Appearance.ForeColor = netBalance >= 0m
            ? Color.FromArgb(13, 71, 161)
            : Color.FromArgb(155, 28, 28);

        UpdateExpenseChart(transactions);
    }

    private void UpdateExpenseChart(List<Transaction> transactions)
    {
        _expenseSeries.Points.Clear();

        Dictionary<string, decimal> expenseByCategory = new();
        foreach (Transaction transaction in transactions)
        {
            if (transaction.Category?.Type != CategoryType.Gider)
            {
                continue;
            }

            string categoryName = transaction.Category.Name;
            if (expenseByCategory.TryGetValue(categoryName, out decimal currentTotal))
            {
                expenseByCategory[categoryName] = currentTotal + transaction.Amount;
            }
            else
            {
                expenseByCategory[categoryName] = transaction.Amount;
            }
        }

        foreach (KeyValuePair<string, decimal> item in expenseByCategory.OrderByDescending(kv => kv.Value))
        {
            _expenseSeries.Points.Add(new SeriesPoint(item.Key, Convert.ToDouble(item.Value)));
        }
    }
}
