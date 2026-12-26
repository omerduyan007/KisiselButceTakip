using DevExpress.Utils;
using DevExpress.XtraEditors;
using DevExpress.XtraEditors.Controls;
using DevExpress.XtraGrid;
using DevExpress.XtraGrid.Columns;
using DevExpress.XtraGrid.Views.Base;
using DevExpress.XtraGrid.Views.Grid;
using KisiselButceTakip.Models;
using KisiselButceTakip.Services;

namespace KisiselButceTakip.Forms;

/// <summary>
/// Seçili dönem için yapay zeka veya kural tabanlı tasarruf önerisi üreten ve geçmiş önerileri listeleyen formdur.
/// </summary>
public class AiAdviceForm : XtraForm
{
    private readonly AdviceService _adviceService = new();

    private ComboBoxEdit _cmbMonth = null!;
    private SpinEdit _spYear = null!;
    private SimpleButton _btnGenerate = null!;
    private LabelControl _lblSource = null!;
    private MemoEdit _memoAdvice = null!;
    private GridControl _gridControl = null!;
    private GridView _gridView = null!;

    public AiAdviceForm()
    {
        InitializeLayout();
        LoadHistory();
    }

    private void InitializeLayout()
    {
        Text = "Kişisel Bütçe Takip - Yapay Zeka Önerisi";
        StartPosition = FormStartPosition.CenterParent;
        MinimumSize = new Size(760, 560);
        ClientSize = new Size(860, 640);

        // Üst kontrol paneli
        PanelControl topPanel = new()
        {
            Dock = DockStyle.Top,
            Height = 56,
            Padding = new Padding(12, 10, 12, 10)
        };

        LabelControl lblMonth = new()
        {
            Text = "Ay:",
            Location = new Point(12, 18),
            AutoSizeMode = LabelAutoSizeMode.Default
        };

        _cmbMonth = new ComboBoxEdit
        {
            Location = new Point(40, 14),
            Width = 125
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

        LabelControl lblYear = new()
        {
            Text = "Yıl:",
            Location = new Point(180, 18),
            AutoSizeMode = LabelAutoSizeMode.Default
        };

        _spYear = new SpinEdit
        {
            Location = new Point(208, 14),
            Width = 85
        };
        _spYear.Properties.MinValue = 2000;
        _spYear.Properties.MaxValue = 2100;
        _spYear.Properties.IsFloatValue = false;
        _spYear.Value = DateTime.Today.Year;

        _btnGenerate = new SimpleButton
        {
            Text = "Öneri Üret",
            Location = new Point(312, 13),
            Width = 130,
            Height = 30
        };
        _btnGenerate.Appearance.BackColor = Color.FromArgb(240, 138, 36);
        _btnGenerate.Appearance.ForeColor = Color.White;
        _btnGenerate.Appearance.Font = new Font("Segoe UI", 9f, FontStyle.Bold);
        _btnGenerate.Appearance.Options.UseBackColor = true;
        _btnGenerate.Appearance.Options.UseForeColor = true;
        _btnGenerate.Appearance.Options.UseFont = true;
        _btnGenerate.Click += BtnGenerate_Click;

        _lblSource = new LabelControl
        {
            Text = "Kaynak: -",
            Location = new Point(460, 18),
            AutoSizeMode = LabelAutoSizeMode.Default
        };
        _lblSource.Appearance.Font = new Font("Segoe UI", 9.5f, FontStyle.Bold);
        _lblSource.Appearance.Options.UseFont = true;

        topPanel.Controls.AddRange(new Control[]
        {
            lblMonth,
            _cmbMonth,
            lblYear,
            _spYear,
            _btnGenerate,
            _lblSource
        });

        // Orta bölüm: üstte öneri metni, altta geçmiş öneriler
        TableLayoutPanel contentLayout = new()
        {
            Dock = DockStyle.Fill,
            ColumnCount = 1,
            RowCount = 3,
            Padding = new Padding(12, 8, 12, 8)
        };
        contentLayout.RowStyles.Add(new RowStyle(SizeType.Percent, 48f));
        contentLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 26));
        contentLayout.RowStyles.Add(new RowStyle(SizeType.Percent, 52f));

        _memoAdvice = new MemoEdit
        {
            Dock = DockStyle.Fill
        };
        _memoAdvice.Properties.ReadOnly = true;
        _memoAdvice.Properties.ScrollBars = ScrollBars.Vertical;
        _memoAdvice.Properties.Appearance.Font = new Font("Segoe UI", 10f);
        _memoAdvice.Properties.Appearance.Options.UseFont = true;

        LabelControl lblHistory = new()
        {
            Text = "Geçmiş Öneriler",
            Dock = DockStyle.Fill,
            AutoSizeMode = LabelAutoSizeMode.None
        };
        lblHistory.Appearance.Font = new Font("Segoe UI", 9.5f, FontStyle.Bold);
        lblHistory.Appearance.TextOptions.VAlignment = VertAlignment.Bottom;
        lblHistory.Appearance.Options.UseFont = true;

        _gridControl = new GridControl
        {
            Dock = DockStyle.Fill
        };
        _gridView = new GridView(_gridControl);
        _gridControl.MainView = _gridView;
        _gridControl.ViewCollection.AddRange(new BaseView[] { _gridView });

        ConfigureGridView();

        contentLayout.Controls.Add(_memoAdvice, 0, 0);
        contentLayout.Controls.Add(lblHistory, 0, 1);
        contentLayout.Controls.Add(_gridControl, 0, 2);

        // Alt bilgilendirme notu
        PanelControl bottomPanel = new()
        {
            Dock = DockStyle.Bottom,
            Height = 32,
            Padding = new Padding(12, 6, 12, 6)
        };

        LabelControl lblDisclaimer = new()
        {
            Text = "Öneriler bilgilendirme amaçlıdır, finansal tavsiye değildir.",
            Dock = DockStyle.Fill,
            AutoSizeMode = LabelAutoSizeMode.None
        };
        lblDisclaimer.Appearance.Font = new Font("Segoe UI", 8.5f, FontStyle.Italic);
        lblDisclaimer.Appearance.ForeColor = Color.DimGray;
        lblDisclaimer.Appearance.TextOptions.VAlignment = VertAlignment.Center;
        lblDisclaimer.Appearance.Options.UseFont = true;
        lblDisclaimer.Appearance.Options.UseForeColor = true;
        bottomPanel.Controls.Add(lblDisclaimer);

        Controls.Add(contentLayout);
        Controls.Add(topPanel);
        Controls.Add(bottomPanel);
    }

    private void ConfigureGridView()
    {
        _gridView.OptionsBehavior.Editable = false;
        _gridView.OptionsView.ShowGroupPanel = false;
        _gridView.OptionsSelection.EnableAppearanceFocusedCell = false;

        _gridView.Columns.Clear();

        GridColumn colCreatedAt = _gridView.Columns.AddVisible(nameof(AiAdvice.CreatedAt), "Tarih");
        colCreatedAt.DisplayFormat.FormatType = FormatType.DateTime;
        colCreatedAt.DisplayFormat.FormatString = "dd.MM.yyyy HH:mm";
        colCreatedAt.Width = 150;

        GridColumn colMonth = _gridView.Columns.AddVisible(nameof(AiAdvice.Month), "Ay");
        colMonth.Width = 70;

        GridColumn colYear = _gridView.Columns.AddVisible(nameof(AiAdvice.Year), "Yıl");
        colYear.Width = 80;

        GridColumn colSource = _gridView.Columns.AddVisible(nameof(AiAdvice.Source), "Kaynak");
        colSource.Width = 160;

        _gridView.FocusedRowChanged += GridView_FocusedRowChanged;
    }

    private void GridView_FocusedRowChanged(object sender, FocusedRowChangedEventArgs e)
    {
        if (_gridView.GetFocusedRow() is AiAdvice selected)
        {
            DisplayAdvice(selected);
        }
    }

    private void DisplayAdvice(AiAdvice advice)
    {
        _memoAdvice.Text = advice.Text;
        _lblSource.Text = $"Kaynak: {advice.Source}";
    }

    private void LoadHistory()
    {
        ServiceResult<List<AiAdvice>> result = _adviceService.GetHistory();
        if (!result.Success)
        {
            MessageBox.Show(result.Message, "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
            return;
        }

        List<AiAdvice> history = result.Data ?? [];
        _gridControl.DataSource = history;
        _gridView.BestFitColumns();

        if (history.Count > 0 && string.IsNullOrWhiteSpace(_memoAdvice.Text))
        {
            DisplayAdvice(history[0]);
        }
    }

    private async void BtnGenerate_Click(object? sender, EventArgs e)
    {
        int year = Convert.ToInt32(_spYear.Value);
        int month = _cmbMonth.SelectedIndex + 1;

        _btnGenerate.Enabled = false;
        _btnGenerate.Text = "Hazırlanıyor...";
        Cursor = Cursors.WaitCursor;

        try
        {
            ServiceResult<AiAdvice> result = await _adviceService.GenerateAsync(year, month);
            if (!result.Success || result.Data is null)
            {
                MessageBox.Show(result.Message, "Hata", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            DisplayAdvice(result.Data);
            LoadHistory();
        }
        finally
        {
            Cursor = Cursors.Default;
            _btnGenerate.Text = "Öneri Üret";
            _btnGenerate.Enabled = true;
        }
    }
}
